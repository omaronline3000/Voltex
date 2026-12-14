using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Voltex.Core.Helpers;
using Voltex.Core.Interfaces;

namespace Voltex.Infrastructure.Services
{
    public class PaymobWebhookService
    {
        private readonly PaymobSettings _settings;
        private readonly IUnitOfWork _unitOfWork;
        public PaymobWebhookService(IOptions<PaymobSettings> options, IUnitOfWork unitOfWork)
        {
            _settings = options.Value;
            _unitOfWork = unitOfWork;
        }

        public bool VerifyHmac(JsonElement callback, string? receivedHmac)
        {
            if (string.IsNullOrWhiteSpace(receivedHmac) ||
                receivedHmac.Length != 128)
                return false;

            var obj = callback.GetProperty("obj");

            var order = obj.GetProperty("order");
            var sourceData = obj.GetProperty("source_data");

            var values = new[]
            {
            GetValue(obj, "amount_cents"),
            GetValue(obj, "created_at"),
            GetValue(obj, "currency"),
            GetValue(obj, "error_occured"),
            GetValue(obj, "has_parent_transaction"),
            GetValue(obj, "id"),
            GetValue(obj, "integration_id"),
            GetValue(obj, "is_3d_secure"),
            GetValue(obj, "is_auth"),
            GetValue(obj, "is_capture"),
            GetValue(obj, "is_refunded"),
            GetValue(obj, "is_standalone_payment"),
            GetValue(obj, "is_voided"),
            GetValue(order, "id"),
            GetValue(obj, "owner"),
            GetValue(obj, "pending"),
            GetValue(sourceData, "pan"),
            GetValue(sourceData, "sub_type"),
            GetValue(sourceData, "type"),
            GetValue(obj, "success")
        };

            var data = string.Concat(values);

            using var hmac = new HMACSHA512(
                Encoding.UTF8.GetBytes(_settings.HmacSecret));

            var hash = hmac.ComputeHash(
                Encoding.UTF8.GetBytes(data));

            var calculatedHmac = Convert.ToHexString(hash).ToLowerInvariant();

            return CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(calculatedHmac),
                Encoding.UTF8.GetBytes(receivedHmac.ToLowerInvariant()));
        }

        public async Task ProcessCallbackAsync(JsonElement callback)
        {
            var obj = callback.GetProperty("obj");

            var paymobOrderId = obj
                .GetProperty("order")
                .GetProperty("id")
                .GetInt64();

            var transactionId = obj.GetProperty("id").GetInt64();

            var amount = obj.GetProperty("amount_cents").GetInt32();

            var currency = obj.GetProperty("currency").GetString();

            var success = obj.GetProperty("success").GetBoolean();

            var pending = obj.GetProperty("pending").GetBoolean();

            var errorOccurred = obj.GetProperty("error_occured").GetBoolean();

            var integrationId = obj.GetProperty("integration_id").GetInt32();

            await _unitOfWork.ExecuteTransaction(async () =>
            {
                var order = await _unitOfWork.orderRepository
            .GetByPaymentOrderId(paymobOrderId, o => o.orderItems) ?? throw new KeyNotFoundException("Order not found.");
                
                // Idempotency
                if (order.PaymobTransactionId == transactionId)
                    return;

                if (order.OrderStatus == PaymentStatus.PaymentSucceeded)
                    return;

                if (pending)
                    return;

                var expectedAmount = checked(
                    (int)Math.Round(
                        order.GetTotal() * 100,
                        MidpointRounding.AwayFromZero));

                if (amount != expectedAmount ||
                    currency != _settings.Currency ||
                    integrationId != _settings.IntegrationId)
                {
                    throw new InvalidOperationException(
                        "Payment details do not match the order.");
                }

                if (success)
                {
                    foreach (var item in order.orderItems)
                    
                    {
                        var product = await _unitOfWork.productRepository
                            .GetByIdAsync(item.ProductItemId) ?? throw new InvalidDataException("Product not found.");

                        if (product.Stock < item.Quantity)
                            throw new InvalidOperationException(
                                $"Insufficient stock for product {product.Id}.");

                        product.Stock -= item.Quantity;

                        await _unitOfWork.productRepository.UpdateAsync(product);
                    }

                    order.OrderStatus = PaymentStatus.PaymentSucceeded;
                }
                else
                {
                    order.OrderStatus = PaymentStatus.PaymentFailed;
                }

                order.PaymobTransactionId = transactionId;

                await _unitOfWork.orderRepository.UpdateAsync(order);
            });
        }



        private static string GetValue(JsonElement element, string property)
        {
            var value = element.GetProperty(property);

            return value.ValueKind switch
            {
                JsonValueKind.String => value.GetString()!,
                JsonValueKind.Number => value.GetRawText(),
                JsonValueKind.True => "true",
                JsonValueKind.False => "false",
                _ => throw new InvalidOperationException(
                    $"Unexpected null or unsupported HMAC field: {property}")
            };
        }


    }
}
