using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Security.Cryptography;

using QRCoder;

using OtpSharp;

namespace Authenticatr.Core {
    public class OATHHelper {
        public static bool CheckToken(string mToken, byte[] mSeed) {
            Totp totp = new Totp(mSeed);
            long mTimeStepMatched = 0;
            return totp.VerifyTotp(mToken, out mTimeStepMatched, new VerificationWindow( Settings.Settings.Instance().VerificationPrevious, Settings.Settings.Instance().VerificationNext ) );
        }

        public static bool CheckSaltedToken(string mSalt, string mSaltedValue, byte[] mSeed, out string mToken) {
            // The version of OtpSharp currently available via NuGet (1.3.0.4) no longer exposes
            // Totp.VerifyTotpHashed (it was present only in a locally vendored, pre-release build
            // of the library). This reimplements the same salted-hash verification logic using
            // only the public Totp API: for each candidate time step within the configured
            // verification window, compute the TOTP value for that time, SHA1-hash it together
            // with the supplied salt and compare against the supplied salted value.
            mToken = string.Empty;

            Totp totp = new Totp(mSeed);
            int mPrevious = Settings.Settings.Instance().VerificationPrevious;
            int mNext = Settings.Settings.Instance().VerificationNext;
            int mStepSeconds = 30;

            DateTime mNow = DateTime.UtcNow;

            foreach (int mOffset in GetVerificationOffsets(mPrevious, mNext)) {
                DateTime mCandidateTime = mNow.AddSeconds(mOffset * mStepSeconds);
                string mCandidateTotp = totp.ComputeTotp(mCandidateTime);

                if (IsSaltedHashMatch(mSalt, mCandidateTotp, mSaltedValue)) {
                    mToken = mCandidateTotp;
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Returns the sequence of time-step offsets to check, in the same order as the original
        /// OtpSharp VerificationWindow.ValidationCandidates implementation: the current step
        /// first, then steps going backwards (most recent first), then steps going forwards.
        /// </summary>
        private static IEnumerable<int> GetVerificationOffsets(int previous, int next) {
            yield return 0;
            for (int i = 1; i <= previous; i++) {
                yield return -i;
            }
            for (int i = 1; i <= next; i++) {
                yield return i;
            }
        }

        private static bool IsSaltedHashMatch(string salt, string totpValue, string saltedValueToCompare) {
            using (SHA1 mSha1 = SHA1.Create()) {
                byte[] mBytes = Encoding.ASCII.GetBytes(salt + totpValue);
                byte[] mHash = mSha1.ComputeHash(mBytes);
                string mHashString = BitConverter.ToString(mHash).Replace("-", string.Empty);
                return mHashString == saltedValueToCompare;
            }
        }

        public static string GetTokenValue(byte[] mSeed, out int mSecondsLeft) {
            Totp totp = new Totp(mSeed);
            string tokenVal = totp.ComputeTotp();
            mSecondsLeft = totp.RemainingSeconds();
            return tokenVal;
        }

        public static bool AuthenticateUser(string mUsername, string mToken) {
            bool mAuthenticated = false;
            User.AuthenticatedUser mUser = User.AuthenticatedUser.GetUser(mUsername);
            if (mUser != null && mUser.Status == User.AuthenticatedUser.STATUS_OK) {
                mAuthenticated = CheckToken(mToken, mUser.SecretKey);
            }
            return mAuthenticated;
        }

        public static Image GenerateQRCode(string mUsername, byte[] mSeed) {
            string mOtpString = GenerateOtpAuthKeyBundleString(mUsername, mSeed);
            using (QRCodeGenerator mGenerator = new QRCodeGenerator())
            using (QRCodeData mData = mGenerator.CreateQrCode(mOtpString, QRCodeGenerator.ECCLevel.Q))
            using (QRCode mQrCode = new QRCode(mData)) {
                return mQrCode.GetGraphic(10);
            }
        }

        public static string GenerateOtpAuthKeyBundleString(string mUsername, byte[] mSeed) {
            string mSeedString = Base32.Base32Encoder.Encode(mSeed);
            return "otpauth://totp/Authenticatr:" + mUsername + "?secret=" + mSeedString + "&issuer=Authenticatr";
        }

        public static string GenerateOtpAuthKeyString(string mUsername, byte[] mSeed) {
            return Base32.Base32Encoder.Encode(mSeed);
        }

        public static byte[] GetNewSeed() {
            byte[] mArray = new byte[20];
            RNGCryptoServiceProvider crypto = new RNGCryptoServiceProvider();
            crypto.GetBytes(mArray);
            return mArray;
        }

        public static void ExportToken(string mIdentifier, byte[] mSeed, Stream mStream) {
            XmlDocument mDoc = new XmlDocument();
            XmlDeclaration mDeclaration = mDoc.CreateXmlDeclaration("1.0", "UTF-8", null );
            XmlElement mRoot = mDoc.DocumentElement;
            mDoc.InsertBefore( mDeclaration, mRoot);

            XmlElement mContainer = mDoc.CreateElement( string.Empty, "KeyContainer", string.Empty );
            XmlAttribute mContainerVersion = mDoc.CreateAttribute( string.Empty, "Version", string.Empty );
            mContainerVersion.Value = "1.0";
            mContainer.Attributes.Append(mContainerVersion);
            mDoc.AppendChild(mContainer);

            XmlElement mPackage = mDoc.CreateElement( string.Empty, "KeyPackage", string.Empty );
            mContainer.AppendChild(mPackage);

            XmlElement mDeviceInfo = mDoc.CreateElement( string.Empty, "DeviceInfo", string.Empty );
            mPackage.AppendChild(mDeviceInfo);

            XmlElement mManufacturer = mDoc.CreateElement( string.Empty, "Manufacturer", string.Empty );
            mManufacturer.InnerText = "Lothian Productions";
            mDeviceInfo.AppendChild(mManufacturer);

            XmlElement mKey = mDoc.CreateElement( string.Empty, "Key", string.Empty );
            XmlAttribute mKeyId = mDoc.CreateAttribute( string.Empty, "Id", string.Empty );
            mKeyId.Value = mIdentifier;
            XmlAttribute mKeyAlgorithm = mDoc.CreateAttribute( string.Empty, "Algorithm", string.Empty );
            mKeyAlgorithm.Value = "urn:ietf:params:xml:ns:keyprov:pskc#totp";
            mKey.Attributes.Append(mKeyId);
            mKey.Attributes.Append(mKeyAlgorithm);
            mPackage.AppendChild(mKey);

            XmlElement mUsage = mDoc.CreateElement( string.Empty, "Usage", string.Empty );
            XmlAttribute mUsageOTP = mDoc.CreateAttribute( string.Empty, "OTP", string.Empty );
            mUsageOTP.Value = "true";
            mUsage.Attributes.Append(mUsageOTP);
            mKey.AppendChild(mUsage);

            XmlElement mResponseFormat = mDoc.CreateElement( string.Empty, "ResponseFormat", string.Empty );
            XmlAttribute mResponseFormatLength = mDoc.CreateAttribute( string.Empty, "Length", string.Empty );
            mResponseFormatLength.Value = "6";
            mResponseFormat.Attributes.Append(mResponseFormatLength);
            XmlAttribute mResponseFormatEncoding = mDoc.CreateAttribute( string.Empty, "Encoding", string.Empty );
            mResponseFormatEncoding.Value = "DECIMAL";
            mResponseFormat.Attributes.Append(mResponseFormatEncoding);
            mUsage.AppendChild(mResponseFormat);

            XmlElement mData = mDoc.CreateElement( string.Empty, "Data", string.Empty );
            mKey.AppendChild(mData);

            XmlElement mSecret = mDoc.CreateElement( string.Empty, "Secret", string.Empty );
            mData.AppendChild(mSecret);

            XmlElement mPlainValue = mDoc.CreateElement( string.Empty, "PlainValue", string.Empty );
            mPlainValue.InnerText = Convert.ToBase64String(mSeed);
            mSecret.AppendChild(mPlainValue);

            XmlElement mTime = mDoc.CreateElement( string.Empty, "Time", string.Empty );
            mData.AppendChild(mTime);

            mPlainValue = mDoc.CreateElement( string.Empty, "PlainValue", string.Empty );
            mPlainValue.InnerText = "0";
            mTime.AppendChild(mPlainValue);

            XmlElement mTimeInterval = mDoc.CreateElement( string.Empty, "TimeInterval", string.Empty );
            mData.AppendChild(mTimeInterval);

            mPlainValue = mDoc.CreateElement( string.Empty, "PlainValue", string.Empty );
            mPlainValue.InnerText = "30";
            mTimeInterval.AppendChild(mPlainValue);

            mDoc.Save(mStream);
        }
    }
}
