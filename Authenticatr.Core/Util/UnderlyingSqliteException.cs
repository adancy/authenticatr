/// ***************************************************************************
/// This file and its related files are protected by copyright and intellectual
/// property disclaimers. Use of it by you or your organisation must be covered
/// by prior agreement, and may involve NDA and other restriction. Duplication,
/// distribution or disclosure of any part of this file are likely prohibited,
/// and violations of the licensing terms will be pursued by law.
/// ***************************************************************************
/// Further details of the stock LothianProductionsCommon usage agreement are
/// available at: http://www.lothianproductions.co.uk/lpc/#license
/// ***************************************************************************
using System;

namespace Authenticatr.Core.Util {
    public class UnderlyingSqliteException : ApplicationException {
        public UnderlyingSqliteException(String message)
            : base(message) {
        }

        public UnderlyingSqliteException(String message, Exception innerException)
            : base(message, innerException) {
        }
    }
}
