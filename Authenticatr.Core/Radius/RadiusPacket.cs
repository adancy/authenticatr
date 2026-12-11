using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Authenticatr.Core.Radius {
    /// <summary>
    /// Minimal RADIUS packet implementation (RFC 2865) covering only what is required
    /// to support Access-Request / Access-Accept / Access-Reject exchanges.
    /// Replaces the previously used (and no longer available as a NuGet package) TinyRadius.Net library.
    /// </summary>
    public class RadiusPacket {
        public const byte AccessRequest = 1;
        public const byte AccessAccept = 2;
        public const byte AccessReject = 3;
        public const byte AccountingRequest = 4;
        public const byte AccountingResponse = 5;

        public byte Type { get; set; }
        public byte Identifier { get; set; }
        public byte[] Authenticator { get; set; }
        public List<RadiusAttribute> Attributes { get; set; } = new List<RadiusAttribute>();

        /// <summary>
        /// True if this packet (as received) carried a Message-Authenticator attribute (RFC 2869 section 5.14)
        /// whose HMAC-MD5 value validated correctly against the shared secret. Required to mitigate
        /// Blast-RADIUS (CVE-2024-3596) MD5 response-forgery attacks - see <see cref="Parse"/>.
        /// </summary>
        public bool HasValidMessageAuthenticator { get; private set; }

        /// <summary>
        /// True if this packet (as received) carried a Message-Authenticator attribute (RFC 2869 section 5.14)
        /// at all, regardless of whether it validated correctly. Used to distinguish "no attribute present"
        /// (legacy client, logged as a warning) from "attribute present but invalid" (likely tampering or a
        /// shared secret mismatch, rejected outright) - see <see cref="RadiusProxy.HandlePacket"/>.
        /// </summary>
        public bool HasMessageAuthenticator { get; private set; }

        public RadiusPacket() { }

        public RadiusPacket(byte type, byte identifier) {
            Type = type;
            Identifier = identifier;
        }

        public RadiusAttribute GetAttribute(byte type) {
            return Attributes.FirstOrDefault(a => a.Type == type);
        }

        public void CopyProxyState(RadiusPacket source) {
            if (source == null) return;
            foreach (RadiusAttribute mAttr in source.Attributes) {
                if (mAttr.Type == RadiusAttributeType.ProxyState) {
                    Attributes.Add(mAttr);
                }
            }
        }

        /// <summary>
        /// Parses a raw RADIUS packet received from the network. Returns an <see cref="AccessRequest"/>
        /// instance when the packet type is Access-Request, otherwise a generic <see cref="RadiusPacket"/>.
        /// </summary>
        public static RadiusPacket Parse(byte[] data, int length, string sharedSecret) {
            if (data == null || length < 20) {
                throw new ArgumentException("Packet too short to be a valid RADIUS packet");
            }

            byte mType = data[0];
            byte mIdentifier = data[1];
            int mLength = (data[2] << 8) | data[3];
            byte[] mAuthenticator = new byte[16];
            Array.Copy(data, 4, mAuthenticator, 0, 16);

            RadiusPacket mPacket = mType == AccessRequest
                ? new AccessRequest()
                : new RadiusPacket();

            mPacket.Type = mType;
            mPacket.Identifier = mIdentifier;
            mPacket.Authenticator = mAuthenticator;

            int mOffset = 20;
            while (mOffset < mLength && mOffset < length) {
                byte mAttrType = data[mOffset];
                byte mAttrLength = data[mOffset + 1];
                if (mAttrLength < 2) break;
                int mValueLength = mAttrLength - 2;
                byte[] mValue = new byte[mValueLength];
                Array.Copy(data, mOffset + 2, mValue, 0, mValueLength);
                mPacket.Attributes.Add(new RadiusAttribute(mAttrType, mValue));
                mOffset += mAttrLength;
            }

            mPacket.HasMessageAuthenticator = mPacket.GetAttribute(RadiusAttributeType.MessageAuthenticator) != null;
            mPacket.HasValidMessageAuthenticator = ValidateMessageAuthenticator(mPacket, data, mLength, sharedSecret);

            if (mPacket is AccessRequest mAccessRequest) {
                mAccessRequest.DecodeUserDetails(sharedSecret);
            }

            return mPacket;
        }

        /// <summary>
        /// Validates the Message-Authenticator attribute (RFC 2869 section 5.14), if present, by
        /// recomputing HMAC-MD5(packet-with-attribute-zeroed, sharedSecret) and comparing to the
        /// received value. This check is the key mitigation for Blast-RADIUS (CVE-2024-3596), which
        /// otherwise allows an on-path attacker to forge RADIUS responses using an MD5 collision
        /// against the legacy (Request/Response) Authenticator alone. Returns true when the
        /// attribute is absent entirely (tracked separately via HasMessageAuthenticator, so legacy
        /// clients that never send one aren't rejected outright) - a present-but-malformed or
        /// mismatched attribute (tampering / wrong shared secret) is always treated as invalid.
        /// </summary>
        private static bool ValidateMessageAuthenticator(RadiusPacket packet, byte[] rawData, int length, string sharedSecret) {
            RadiusAttribute mAttr = packet.GetAttribute(RadiusAttributeType.MessageAuthenticator);
            if (mAttr == null) {
                return true;
            }
            if (mAttr.RawValue == null || mAttr.RawValue.Length != 16) {
                return false;
            }

            byte[] mReceivedValue = (byte[])mAttr.RawValue.Clone();

            // Recompute over a copy of the raw packet bytes with the Message-Authenticator
            // attribute's value zeroed out, as required by RFC 2869.
            byte[] mBuffer = new byte[length];
            Array.Copy(rawData, 0, mBuffer, 0, length);
            ZeroMessageAuthenticatorValue(mBuffer, length);

            byte[] mSecretBytes = Encoding.UTF8.GetBytes(sharedSecret ?? string.Empty);
            byte[] mComputed;
            using (HMACMD5 mHmac = new HMACMD5(mSecretBytes)) {
                mComputed = mHmac.ComputeHash(mBuffer, 0, length);
            }

            return FixedTimeEquals(mComputed, mReceivedValue);
        }

        private static void ZeroMessageAuthenticatorValue(byte[] data, int length) {
            int mOffset = 20;
            while (mOffset < length) {
                byte mAttrType = data[mOffset];
                byte mAttrLength = data[mOffset + 1];
                if (mAttrLength < 2) break;
                if (mAttrType == RadiusAttributeType.MessageAuthenticator) {
                    for (int i = mOffset + 2; i < mOffset + mAttrLength && i < length; i++) {
                        data[i] = 0;
                    }
                }
                mOffset += mAttrLength;
            }
        }

        private static bool FixedTimeEquals(byte[] a, byte[] b) {
            if (a.Length != b.Length) return false;
            int mDiff = 0;
            for (int i = 0; i < a.Length; i++) {
                mDiff |= a[i] ^ b[i];
            }
            return mDiff == 0;
        }

        /// <summary>
        /// Encodes this packet (typically a response packet such as Access-Accept/Access-Reject) into
        /// RADIUS wire format, computing the correct response authenticator for the given request.
        /// A Message-Authenticator attribute (RFC 2869) is always added/recomputed on the response -
        /// this is required to mitigate Blast-RADIUS (CVE-2024-3596).
        /// </summary>
        public byte[] ToBytes(string sharedSecret, byte[] requestAuthenticator) {
            // Remove any existing Message-Authenticator so we don't duplicate it, then add a
            // placeholder (zeroed) one so it is accounted for in the length/offsets while we
            // compute its real value below.
            Attributes.RemoveAll(a => a.Type == RadiusAttributeType.MessageAuthenticator);
            RadiusAttribute mMessageAuthAttr = new RadiusAttribute(RadiusAttributeType.MessageAuthenticator, new byte[16]);
            Attributes.Add(mMessageAuthAttr);

            using (MemoryStream mAttrStream = new MemoryStream()) {
                foreach (RadiusAttribute mAttr in Attributes) {
                    byte[] mAttrBytes = mAttr.ToBytes();
                    mAttrStream.Write(mAttrBytes, 0, mAttrBytes.Length);
                }
                byte[] mAttrBytesAll = mAttrStream.ToArray();

                int mLength = 20 + mAttrBytesAll.Length;
                byte[] mPacket = new byte[mLength];
                mPacket[0] = Type;
                mPacket[1] = Identifier;
                mPacket[2] = (byte)((mLength >> 8) & 0xFF);
                mPacket[3] = (byte)(mLength & 0xFF);
                Array.Copy(requestAuthenticator, 0, mPacket, 4, 16);
                Array.Copy(mAttrBytesAll, 0, mPacket, 20, mAttrBytesAll.Length);

                byte[] mSecretBytes = Encoding.UTF8.GetBytes(sharedSecret ?? string.Empty);

                // Compute Message-Authenticator: HMAC-MD5 over the packet (with the request
                // authenticator in place and the Message-Authenticator value zeroed), keyed with
                // the shared secret (RFC 2869 section 5.14).
                byte[] mMessageAuthValue;
                using (HMACMD5 mHmac = new HMACMD5(mSecretBytes)) {
                    mMessageAuthValue = mHmac.ComputeHash(mPacket, 0, mPacket.Length);
                }
                int mMessageAuthOffset = mLength - 16;
                Array.Copy(mMessageAuthValue, 0, mPacket, mMessageAuthOffset, 16);

                // Compute the legacy Response Authenticator (RFC 2865) last, over the packet
                // including the now-populated Message-Authenticator value.
                using (MD5 mMd5 = MD5.Create()) {
                    byte[] mToHash = new byte[mPacket.Length + mSecretBytes.Length];
                    Array.Copy(mPacket, 0, mToHash, 0, mPacket.Length);
                    Array.Copy(mSecretBytes, 0, mToHash, mPacket.Length, mSecretBytes.Length);
                    byte[] mResponseAuthenticator = mMd5.ComputeHash(mToHash);
                    Array.Copy(mResponseAuthenticator, 0, mPacket, 4, 16);
                }

                return mPacket;
            }
        }
    }

    /// <summary>
    /// Common RADIUS attribute type numbers used by this application (RFC 2865).
    /// </summary>
    public static class RadiusAttributeType {
        public const byte UserName = 1;
        public const byte UserPassword = 2;
        public const byte NasIpAddress = 4;
        public const byte NasPortType = 61;
        public const byte CallingStationId = 31;
        public const byte ProxyState = 33;
        public const byte MessageAuthenticator = 80;
    }
}
