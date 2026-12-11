using System.Net;

namespace Authenticatr.Core.Radius {
    /// <summary>
    /// Represents a remote RADIUS endpoint (address/port) together with its shared secret.
    /// </summary>
    public class RadiusEndpoint {
        public IPEndPoint EndPoint { get; set; }
        public string SharedSecret { get; set; }

        public RadiusEndpoint(IPEndPoint endPoint, string sharedSecret) {
            EndPoint = endPoint;
            SharedSecret = sharedSecret;
        }
    }
}
