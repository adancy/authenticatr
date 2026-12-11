using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Authenticatr.Core.PSKC {
    class EncryptionDetails {
        public EncryptionDetails() { }

        protected byte[] _salt;
        public byte[] Salt {
            get { return _salt; }
            set { _salt = value; }
        }

        protected int _iterations;
        public int Iterations {
            get { return _iterations; }
            set { _iterations = value; }
        }

        protected int _keyLength;
        public int KeyLength {
            get { return _keyLength; }
            set { _keyLength = value; }
        }

        protected string _derivationAlgorithm;
        public string DerivationAlgorithm {
            get { return _derivationAlgorithm; }
            set { _derivationAlgorithm = value; }
        }

        protected string _keyName;
        public string KeyName {
            get { return _keyName; }
            set { _keyName = value; }
        }
    }
}
