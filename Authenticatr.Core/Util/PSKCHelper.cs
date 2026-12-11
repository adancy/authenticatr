using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Serialization;

using Authenticatr.Core.PSKC;
using Authenticatr.Core.User;

namespace Authenticatr.Core.Util {
    public class PSKCHelper {
        public static KeyContainerType LoadPSKCContainerFromFile(string mFilename) {
            using (FileStream xmlStream = new FileStream(mFilename, FileMode.Open)) {
                XmlSerializer serializer = new XmlSerializer(typeof(KeyContainerType));
                KeyContainerType mType = serializer.Deserialize(xmlStream) as KeyContainerType;
                return mType;
            }
        }

        public static bool IsEncrypted(KeyContainerType mType) {
            if (mType.KeyPackage != null && mType.KeyPackage.Length > 0) {
                if (mType.KeyPackage[0].Key.Data.Secret.Item is EncryptedDataType)
                    return true;
            }
            return false;
        }

        public static AuthenticatedUser[] LoadUsersFromContainer(KeyContainerType mContainer, string mPassword) {
            AuthenticatedUser[] mUsers = null;
            List<AuthenticatedUser> mUserList = new List<AuthenticatedUser>();
            if (mContainer != null) {
                foreach (KeyPackageType mPackage in mContainer.KeyPackage) {
                    KeyType mKey = mPackage.Key;
                    string mId = mKey.Id;
                    string mAlgorithm = mKey.Algorithm;
                    string mSerialNumber = mPackage.DeviceInfo.SerialNo;
                    KeyDataType mData = mKey.Data;
                    binaryDataType mSecretNode = mData.Secret;
                    byte[] mSecretData = GetBinaryNodeValue(mSecretNode, mContainer, mPassword, new byte[] {}  );
                    AuthenticatedUser mNewUser = new AuthenticatedUser(mSerialNumber, 0, mSecretData, AuthenticatedUser.STATUS_OK, "", DateTime.Now, DateHelper.MinValue, "", 0, 0, DateHelper.MinValue, 0);
                    mUserList.Add(mNewUser);
                }
            }
            mUsers = new AuthenticatedUser[mUserList.Count];
            mUserList.CopyTo(mUsers, 0);
            return mUsers;
        }

        public static byte[] GetBinaryNodeValue(binaryDataType mNode, KeyContainerType mContainer, string mPassword, byte[] mIV ) {
            if (mNode.Item is byte[]) {
                return (byte[])mNode.Item;
            } else if (mNode.Item is EncryptedDataType) {
                if (mContainer.EncryptionKey.Items != null && mContainer.EncryptionKey.Items.Length > 0 ) {
                    if (mContainer.EncryptionKey.Items[0] is string) {
                        byte[] mPasswordBytes = HexStringToByteArrayFastest(mPassword);
                        string mResult = DecryptNode((EncryptedDataType)mNode.Item, mPasswordBytes, mIV);
                        byte[] mNodeValue = HexStringToByteArrayFastest(mResult);
                        return mNodeValue;
                    } else if ( mContainer.EncryptionKey.Items[0] is DerivedKeyType ) {
                        DerivedKeyType mDerivedKey = (DerivedKeyType)mContainer.EncryptionKey.Items[0];
                        if (mDerivedKey.KeyDerivationMethod.Any != null && mDerivedKey.KeyDerivationMethod.Any.Length > 0) {
                            PBKDF2ParameterType mPBKDF2Params = ConvertNode<PBKDF2ParameterType>(mDerivedKey.KeyDerivationMethod.Any[0]);
                            byte[] mSalt = (byte[])mPBKDF2Params.Salt.Item;
                            string mIterationsString = mPBKDF2Params.IterationCount;
                            int mIterations = -1;
                            int.TryParse(mIterationsString, out mIterations);
                            Rfc2898DeriveBytes mDerive;
                            if (mIterations > -1)
                                mDerive = new Rfc2898DeriveBytes(mPassword, mSalt, mIterations);
                            else
                                mDerive = new Rfc2898DeriveBytes(mPassword, mSalt);
                            byte[] mKey = mDerive.GetBytes(16);
                            string mResult = DecryptNode((EncryptedDataType)mNode.Item, mKey, mIV);
                            byte[] mNodeValue = HexStringToByteArrayFastest(mResult);
                            return mNodeValue;
                        }
                    } else {
                        XmlElement mEncElement = (XmlElement)mContainer.EncryptionKey.Items[0];
                        if (mEncElement.Name == "xenc11:DerivedKey") {
                            DerivedKeyType mDerivedKey = ConvertNode<DerivedKeyType>(mEncElement);
                            if (mDerivedKey.KeyDerivationMethod.Any != null && mDerivedKey.KeyDerivationMethod.Any.Length > 0) {
                                PBKDF2ParameterType1 mPBKDF2Params = ConvertNode<PBKDF2ParameterType1>(mDerivedKey.KeyDerivationMethod.Any[0]);
                                byte[] mSalt = (byte[])mPBKDF2Params.Salt.Item;
                                string mIterationsString = mPBKDF2Params.IterationCount;
                                int mIterations = -1;
                                int.TryParse(mIterationsString, out mIterations);
                                Rfc2898DeriveBytes mDerive;
                                if ( mIterations > -1 )
                                    mDerive = new Rfc2898DeriveBytes(mPassword, mSalt, mIterations);
                                else
                                    mDerive = new Rfc2898DeriveBytes(mPassword, mSalt );
                                byte[] mKey = mDerive.GetBytes(16);
                                string mResult = DecryptNode((EncryptedDataType)mNode.Item, mKey, mIV);
                                byte[] mNodeValue = HexStringToByteArrayFastest(mResult);
                                return mNodeValue;
                            }

                            //byte[] mSalt = mDerivedKey.KeyDerivationMethod
                            //Rfc2898DeriveBytes derive = new Rfc2898DeriveBytes(mPassword, mSalt, mIterations);
                        }
                    }
                }
            }
            return null;
        }

        public static void SavePSKCContainerToFile(KeyContainerType mType, string mFilename) {
            using (FileStream xmlStream = new FileStream(mFilename, FileMode.Create)) {
                XmlSerializer serializer = new XmlSerializer(typeof(KeyContainerType));
                serializer.Serialize(xmlStream, mType);
            }
        }

        private static T ConvertNode<T>(XmlNode node) where T : class {
            MemoryStream stm = new MemoryStream();

            StreamWriter stw = new StreamWriter(stm);
            stw.Write(node.OuterXml);
            stw.Flush();

            stm.Position = 0;

            XmlSerializer ser = new XmlSerializer(typeof(T));
            T result = (ser.Deserialize(stm) as T);

            return result;
        }

        private static XmlNode ConvertNode<T>(T toSerialize) {
            XmlDocument doc = new XmlDocument();
            using (XmlWriter writer = doc.CreateNavigator().AppendChild()) {
                new XmlSerializer(typeof(T)).Serialize(writer, toSerialize);
            }
            return doc.DocumentElement;
        }

        public static void SaveUsersToPSKC(AuthenticatedUser[] mUsers, string mFilename, string mPassword) {
            byte[] mPasswordBytes = Encoding.ASCII.GetBytes(mPassword);
            KeyContainerType mContainer = new KeyContainerType();
            List<KeyPackageType> mKeyPackages = new List<KeyPackageType>();
            // Derive key
            Rfc2898DeriveBytes mDerive = new Rfc2898DeriveBytes( mPassword, 10 );
            // Loop through each user to construct XML
            foreach (AuthenticatedUser mUser in mUsers) {
                KeyPackageType mPackage = new KeyPackageType();
                DeviceInfoType mDevice = new DeviceInfoType();
                mDevice.Manufacturer = "iana.0";
                mDevice.UserId = "UID=" + mUser.Username;
                KeyType mKey = new KeyType();
                mKey.Id = mUser.Username;
                mKey.Algorithm = "urn:ietf:params:xml:ns:keyprov:pskc:totp";
                KeyDataType mKeyData = new KeyDataType();
                binaryDataType mSecretNode = new binaryDataType();
                mSecretNode.Item = EncryptNode(mUser.SecretKeyString, null, "http://www.w3.org/2001/04/xmlenc#aes128-cbc", mDerive);
                mKeyData.Secret = mSecretNode;
                mKey.Data = mKeyData;
                mPackage.DeviceInfo = mDevice;
                mPackage.Key = mKey;
                mKeyPackages.Add(mPackage);
            }
            // Add users to the top-level XML
            mContainer.KeyPackage = mKeyPackages.ToArray<KeyPackageType>();
            // Add in PBKDF2 params
            PBKDF2ParameterType mPBKDF2 = new PBKDF2ParameterType();
            mPBKDF2.Salt = new PBKDF2ParameterTypeSalt();
            mPBKDF2.Salt.Item = mDerive.Salt;
            mPBKDF2.IterationCount = mDerive.IterationCount.ToString();
            mPBKDF2.KeyLength = "16";
            KeyDerivationMethodType mDerivationMethod = new KeyDerivationMethodType();
            mDerivationMethod.Algorithm = "http://www.rsasecurity.com/rsalabs/pkcs/schemas/pkcs-5v2-0#pbkdf2";
            XmlElement mPBKDF2Xml = (XmlElement)ConvertNode<PBKDF2ParameterType>( mPBKDF2);
            mDerivationMethod.Any = new XmlElement[] { mPBKDF2Xml };
            DerivedKeyType mDerivedKey = new DerivedKeyType();
            mDerivedKey.KeyDerivationMethod = mDerivationMethod;
            KeyInfoType mEncryptionKey = new KeyInfoType();
            mEncryptionKey.Items = new object[] { mDerivedKey };
            mEncryptionKey.ItemsElementName = new ItemsChoiceType2[] { ItemsChoiceType2.DerivedKey };
            mContainer.EncryptionKey = mEncryptionKey;
            SavePSKCContainerToFile(mContainer, mFilename);
        }

        public static EncryptedDataType EncryptNode(string mNodeData, byte[] mIV, string mAlgorithm, Rfc2898DeriveBytes mDerive) {
            switch (mAlgorithm) {
                case "http://www.w3.org/2001/04/xmlenc#aes128-cbc":
                case "http://www.w3.org/2001/04/xmlenc#aes192-cbc":
                case "http://www.w3.org/2001/04/xmlenc#aes256-cbc":
                    AesManaged mAES = new AesManaged();
                    mAES.Padding = PaddingMode.PKCS7;
                    mAES.Key = mDerive.GetBytes(mAES.KeySize / 8);
                    if (mIV != null && mIV.Length > 0)
                        mAES.IV = mIV;
                    return EncryptNode(mNodeData, mAES);
            }
            return null;
        }

        public static EncryptedDataType EncryptNode(string mNodeData, SymmetricAlgorithm mAlgorithm) {
            EncryptedXml encNode = new EncryptedXml();
            byte[] mNodeDataBytes = Encoding.ASCII.GetBytes(mNodeData);
            byte[] mEncryptedElement = encNode.EncryptData(mNodeDataBytes, mAlgorithm);
            EncryptedDataType edElement = new EncryptedDataType();
            edElement.Type = EncryptedXml.XmlEncElementUrl;
            EncryptionMethodType mMethod = new EncryptionMethodType();
            mMethod.Algorithm = EncryptedXml.XmlEncAES128Url;
            edElement.EncryptionMethod = mMethod;
            CipherDataType mCipherData = new CipherDataType();
            mCipherData.Item = mEncryptedElement;
            edElement.CipherData = mCipherData;
            return edElement;
        }

        public static string DecryptNode(EncryptedDataType mNode, byte[] mKeyPassword, byte[] mIV) {

            string mAlgorithm = mNode.EncryptionMethod.Algorithm;
            if (mAlgorithm.IndexOf('#') > -1)
                mAlgorithm = mAlgorithm.Substring(mAlgorithm.IndexOf('#'));
            switch (mAlgorithm) {
                case "#aes128-cbc":
                case "#aes192-cbc":
                case "#aes256-cbc":
                    AesManaged mAES = new AesManaged();
                    mAES.Padding = PaddingMode.PKCS7;
                    //mAES.Key = StringToByteArrayFastest("12345678901234567890123456789012");
                    //mAES.Key = StringToByteArrayFastest(mKeyPassword);
                    mAES.Key = mKeyPassword;
                    if (mIV != null && mIV.Length > 0)
                        //mAES.IV = StringToByteArrayFastest(mIV);
                        mAES.IV = mIV;
                    //mAES.IV = StringToByteArrayFastest("000102030405060708090a0b0c0d0e0f");
                    return DecryptNode(mNode, mAES );
                case "#tripledes-cbc":
                    return DecryptNode(mNode, new TripleDESCryptoServiceProvider() );
            }
            return "";
        }

        // http://stackoverflow.com/a/9995303
        public static byte[] HexStringToByteArrayFastest(string hex) {
            if (hex.Length % 2 == 1)
                throw new Exception("The binary key cannot have an odd number of digits");

            byte[] arr = new byte[hex.Length >> 1];

            for (int i = 0; i < hex.Length >> 1; ++i) {
                arr[i] = (byte)((GetHexVal(hex[i << 1]) << 4) + (GetHexVal(hex[(i << 1) + 1])));
            }

            return arr;
        }

        // http://stackoverflow.com/a/9995303
        public static int GetHexVal(char hex) {
            int val = (int)hex;
            //For uppercase A-F letters:
            return val - (val < 58 ? 48 : 55);
            //For lowercase a-f letters:
            //return val - (val < 58 ? 48 : 87);
            //Or the two combined, but a bit slower:
            //return val - (val < 58 ? 48 : (val < 97 ? 55 : 87));
        }

        public static bool IsHexString(string value) {
            // String must contain an even number of characters to be valid hexadecimal
            if (value.Length % 2 == 1)
                return false;
            // Now check each character
            string hx = "0123456789ABCDEF";
            foreach (char c in value.ToUpper()) {
                if (!hx.Contains(c))
                    return false;
            }
            return true;
        }

        public static bool IsBase32String(string value) {
            try {
                byte[] data = Base32.Base32Encoder.Decode(value);
            } catch (ArgumentException) {
                return false;
            }
            return true;
        }

        public static byte[] Base32StringToByteArray(string value) {
            if (IsBase32String(value)) {
                return Base32.Base32Encoder.Decode(value);
            }
            return null;
        }

        public static string ByteArrayToBase32String(byte[] value) {
            return Base32.Base32Encoder.Encode(value);
        }

        public static string DecryptNode(EncryptedDataType mNode, SymmetricAlgorithm mAlgorithm) {
            XmlDocument mDoc = new XmlDocument();
            XPathNavigator mNav = mDoc.CreateNavigator();
            using ( XmlWriter mWriter = mNav.AppendChild() ) {
                XmlSerializer mSerializer = new XmlSerializer(typeof(EncryptedDataType));            
                mSerializer.Serialize(mWriter, mNode);
                mWriter.WriteEndDocument();
                mWriter.Flush();
                mWriter.Close();
                return DecryptElement(mDoc, mAlgorithm);
            }
        }

        public static string DecryptElement( XmlDocument mDoc, SymmetricAlgorithm mAlgorithm ) {
            string mResult = "";
            // Find the EncryptedData element in the XmlDocument.
            XmlElement encryptedElement = mDoc.GetElementsByTagName("EncryptedData")[0] as XmlElement;

            // If the EncryptedData element was not found, throw an exception. 
            if (encryptedElement == null) {
                throw new XmlException("The EncryptedData element was not found.");
            }


            // Create an EncryptedData object and populate it.
            EncryptedData edElement = new EncryptedData();
            edElement.LoadXml(encryptedElement);

            // Create a new EncryptedXml object.
            EncryptedXml exml = new EncryptedXml();


            // Decrypt the element using the symmetric key. 
            byte[] rgbOutput = exml.DecryptData(edElement, mAlgorithm);

            // Convert byte array back to string
            mResult = System.Text.Encoding.ASCII.GetString(rgbOutput);
            // Replace the encryptedData element with the plaintext XML element.
            // exml.ReplaceData(encryptedElement, rgbOutput);

            return mResult;
        }
    }
}
