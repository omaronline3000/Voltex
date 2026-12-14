using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using Voltex.Core.Entities.Order;
using Voltex.Core.Helpers;

namespace Voltex.Infrastructure.Data.Config
{
    public class OrderConfigs : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.Property(o => o.SubTotal).HasColumnType("decimal(18,2)");
            builder.HasOne(o => o.DeliveryMethod).WithMany(d => d.orders).HasForeignKey(o => o.DeliverMethodId).OnDelete(deleteBehavior: DeleteBehavior.Cascade);
            builder.Property(o => o.OrderStatus).HasConversion(status => status.ToString(), status => (PaymentStatus)Enum.Parse(typeof(PaymentStatus), status));
        }
    }
}
