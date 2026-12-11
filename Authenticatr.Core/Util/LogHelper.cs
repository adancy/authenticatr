using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Authenticatr.Core.Util {
    public class LogHelper {
        public static void WriteLogEntry(string mEntry, EventLogEntryType mType) {
            string mLog = "Application";
            string mApp = "Authenticatr.Service";
            EventLog mEventLog = new EventLog() { Source = mApp, Log = mLog };
            mEventLog.WriteEntry(mEntry, mType);
        }

        public static void WriteLogEntry(string mEntry) {
            WriteLogEntry(mEntry, EventLogEntryType.Information);
        }
    }
}
