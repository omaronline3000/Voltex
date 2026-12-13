using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Numerics;
using System.Text;
using Voltex.Core.Sharing;

namespace Voltex.Core.Entities.Order
{
    public class Order:BaseEntity<int>
    {
        public Order()
        {
            
        }

        public Order(string clientEmail, decimal subTotal, ShippingData shippingData, DeliveryMethod deliveryMethod, IReadOnlyList<OrderItem> orderItems)
        {
            ClientEmail = clientEmail;
            SubTotal = subTotal;
            ShippingData = shippingData;
            DeliveryMethod = deliveryMethod;
            this.orderItems = orderItems;
        }

        public PaymentStatus OrderStatus { get; set; } = PaymentStatus.Pending;
        public string ClientEmail { get; set; }
        public decimal SubTotal { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public string? PaymobIntentionId { get; set; }
        public long? PaymobOrderId { get; set; }
        public long? PaymobTransactionId { get; set; }
        public int PaymentAttemptCount { get; set; }

        [ForeignKey(nameof(DeliverMethodId))]
        public int DeliverMethodId { get; set; }
        public virtual DeliveryMethod DeliveryMethod { get; set; }

        public virtual ShippingData ShippingData { get; set; }
        public virtual IReadOnlyList<OrderItem> orderItems { get; set; }

        public decimal GetTotal() => SubTotal + DeliveryMethod.Price;
    }
}
