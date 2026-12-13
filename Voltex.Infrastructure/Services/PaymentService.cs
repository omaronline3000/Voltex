using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using Voltex.Core.DTOs;
using Voltex.Core.Interfaces;
using Voltex.Core.Services;
using Voltex.Core.Sharing;

namespace Voltex.Infrastructure.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly PaymobSettings _settings;
        private readonly PaymobClient _paymobClient;
        private readonly IUnitOfWork _unitOfWork;
        public PaymentService(IOptions<PaymobSettings> settings, PaymobClient paymobClient, IUnitOfWork unitOfWork)
        {
            _settings = settings.Value;
            _paymobClient = paymobClient;
            _unitOfWork = unitOfWork;
        }

        public async Task<string> CreatePaymentAsync(int orderId, string buyerMail)
        {
            // get the order 
            var order = await _unitOfWork.orderRepository.GetByIdAsync(orderId, buyerMail,
                [o => o.orderItems,
                o => o.DeliveryMethod,
                o => o.ShippingData]);

            if (order is null)
                return "Error: Order not Exist";

            if (order.ClientEmail != buyerMail)
                return null!;

            if (order.OrderStatus != PaymentStatus.Pending)
                return "Error: This Action Allowed for only Pending orders";

            

            var totoal = order.GetTotal();

            var amountCents = checked((int)Math.Round(totoal * 100, MidpointRounding.AwayFromZero));

            order.PaymentAttemptCount++;

            var request = new PaymobIntentionRequest()
            {
                Amount = amountCents,
                Currency = _settings.Currency,
                PaymentMethods = [_settings.IntegrationId],
                BillingData = new PaymobBillingData()
                {
                    FirstName = order.ShippingData.FName,
                    LastName = order.ShippingData.LName,
                    City = order.ShippingData.City,
                    Country = order.ShippingData.Country,
                    Email = order.ClientEmail,
                    PhoneNumber = order.ShippingData.PhoneNumber,
                    Street = order.ShippingData.Street,
                    State = order.ShippingData.City
                },
                Items = [
                    new PaymobItem(){
                        Name = $"Voltex Order #{order.Id}",
                        Amount = amountCents,
                        Quantity = 1,
                        Description = "Voltex Order Payment"
                    }
                    ],
                SpecialReference = $"VOL-{order.Id}-{order.PaymentAttemptCount}",
                NotificationUrl = _settings.NotificationUrl,
                RedirectionUrl = _settings.RedirectionUrl

            };

            var intention = await _paymobClient.CreateIntentionAsync(request);

            order.PaymobIntentionId = intention.Id;
            order.PaymobOrderId = intention.IntentionOrderId;
           await _unitOfWork.orderRepository.UpdateAsync(order);

            return _paymobClient.BuildCheckoutUrl(intention.ClientSecret);
        }

    }
}
