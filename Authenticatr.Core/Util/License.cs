using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Authenticatr.Core.Util {
    public class License {

        public License() { }
        public License(string mRegisteredName, string mRegisteredCompany, int mUserCount, DateTime mInstallDate, int mLicenseState, string mHash) {
            _registeredName = mRegisteredName;
            _registeredCompany = mRegisteredCompany;
            _userCount = mUserCount;
            _installDate = mInstallDate;
            _licenseState = mLicenseState;
            _hash = mHash;
        }

        public enum LicenseStates {
            Missing = 0,
            Valid = 1,
            Invalid = 2
        }

        protected string _registeredName = "UNLICENSED USER";
        public string RegisteredName {
            get { return _registeredName; }
            set { _registeredName = value; }
        }

        protected string _registeredCompany;
        public string RegisteredCompany {
            get { return _registeredCompany; }
            set { _registeredCompany = value; }
        }

        protected int _userCount = 1;
        public int UserCount {
            get { return _userCount; }
            set { _userCount = value; }
        }

        protected DateTime _installDate = new DateTime(1900,1,1);
        public DateTime InstallDate {
            get { return _installDate; }
            set { _installDate = value; }
        }

        protected int _licenseState = (int)LicenseStates.Missing;
        public int LicenseState {
            get { return _licenseState; }
            set { _licenseState = value; }
        }

        protected string _hash = "";
        public string Hash {
            get { return _hash; }
            set { _hash = value; }
        }
    }
}
