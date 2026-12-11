using System.Security.Cryptography;
using System.Text;

namespace Authenticatr.Core.Radius {
    /// <summary>
    /// Represents a RADIUS Access-Request packet, decoding the User-Name and
    /// (PAP encrypted) User-Password attributes per RFC 2865 section 5.2.
    /// </summary>
    public class AccessRequest : RadiusPacket {
        public string UserName { get; private set; }
        public string Password { get; private set; }

        internal void DecodeUserDetails(string sharedSecret) {
            RadiusAttribute mUserNameAttr = GetAttribute(RadiusAttributeType.UserName);
            if (mUserNameAttr != null) {
                UserName = mUserNameAttr.Value;
            }

            RadiusAttribute mPasswordAttr = GetAttribute(RadiusAttributeType.UserPassword);
            if (mPasswordAttr != null && mPasswordAttr.RawValue != null) {
                Password = DecryptPassword(mPasswordAttr.RawValue, sharedSecret, Authenticator);
            }
        }

        private static string DecryptPassword(byte[] encryptedPassword, string sharedSecret, byte[] requestAuthenticator) {
            byte[] mSecretBytes = Encoding.UTF8.GetBytes(sharedSecret ?? string.Empty);
            byte[] mResult = new byte[encryptedPassword.Length];
            byte[] mPrevBlock = requestAuthenticator;

            using (MD5 mMd5 = MD5.Create()) {
                for (int mBlockIndex = 0; mBlockIndex < encryptedPassword.Length; mBlockIndex += 16) {
                    byte[] mToHash = new byte[mSecretBytes.Length + 16];
                    System.Array.Copy(mSecretBytes, 0, mToHash, 0, mSecretBytes.Length);
                    System.Array.Copy(mPrevBlock, 0, mToHash, mSecretBytes.Length, 16);
                    byte[] mHash = mMd5.ComputeHash(mToHash);

                    byte[] mCipherBlock = new byte[16];
                    System.Array.Copy(encryptedPassword, mBlockIndex, mCipherBlock, 0, 16);

                    for (int mByteIndex = 0; mByteIndex < 16; mByteIndex++) {
                        mResult[mBlockIndex + mByteIndex] = (byte)(mCipherBlock[mByteIndex] ^ mHash[mByteIndex]);
                    }

                    mPrevBlock = mCipherBlock;
                }
            }

            // Strip trailing NUL padding
            int mPlainLength = mResult.Length;
            while (mPlainLength > 0 && mResult[mPlainLength - 1] == 0) {
                mPlainLength--;
            }

            return Encoding.UTF8.GetString(mResult, 0, mPlainLength);
        }
    }
}
