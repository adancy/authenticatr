using System;
using System.Text;

namespace Authenticatr.Core.Radius {
    /// <summary>
    /// Represents a single RADIUS attribute (RFC 2865 section 5).
    /// </summary>
    public class RadiusAttribute {
        public byte Type { get; set; }
        public byte[] RawValue { get; set; }

        public string Value {
            get { return RawValue == null ? null : Encoding.UTF8.GetString(RawValue); }
            set { RawValue = Encoding.UTF8.GetBytes(value ?? string.Empty); }
        }

        public RadiusAttribute() { }

        public RadiusAttribute(byte type, byte[] rawValue) {
            Type = type;
            RawValue = rawValue;
        }

        public RadiusAttribute(byte type, string value) {
            Type = type;
            Value = value;
        }

        public byte[] ToBytes() {
            byte[] mValue = RawValue ?? new byte[0];
            byte[] mBytes = new byte[2 + mValue.Length];
            mBytes[0] = Type;
            mBytes[1] = (byte)(2 + mValue.Length);
            Array.Copy(mValue, 0, mBytes, 2, mValue.Length);
            return mBytes;
        }
    }
}
