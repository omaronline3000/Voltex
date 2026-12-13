using System;
using System.Collections.Generic;
using System.Text;

namespace Voltex.Core.Sharing
{
    public class PaymobSettings
    {
        public string BaseUrl { get; set; } = "https://accept.paymob.com";

        public string SecretKey { get; set; } = string.Empty;

        public string PublicKey { get; set; } = string.Empty;

        public string HmacSecret { get; set; } = string.Empty;

        public string NotificationUrl { get; set; } = string.Empty;
        public string RedirectionUrl { get; set; } = string.Empty;

        public int IntegrationId { get; set; }

        public string Currency { get; set; } = "EGP";
    }
}
