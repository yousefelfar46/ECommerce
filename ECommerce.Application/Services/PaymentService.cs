using AutoMapper;
using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOS.Baskets;
using ECommerce.Application.Specifications;
using ECommerce.Application.Specifications.OrderModule;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Orders;
using ECommerce.Domain.Entities.Products;
using Microsoft.Extensions.Options;

namespace ECommerce.Application.Services
{
    internal class PaymentService : IPaymentService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPaymentGateway _paymentGateway;
        private readonly IMapper _mapper;
        private readonly PaymentGatewaySettings _paymentSettings;

        public PaymentService(IBasketRepository basketRepository,
                               IUnitOfWork unitOfWork,
                               IPaymentGateway paymentGateway /*stripe*/ ,
                               IOptions<PaymentGatewaySettings> options,
                               IMapper mapper)
        {
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
            _paymentGateway = paymentGateway;
            _mapper = mapper;
            _paymentSettings = options.Value;
        }
        public async Task<Result<BasketDto>> CreateOrUpdatePaymentIntentAsync(string basketId, CancellationToken ct = default)
        {
            #region Basket
            var basket = await _basketRepository.GetBasketAsync(basketId);

            if (basket == null)
                return Error.NotFound("Basket Not Found ", $"Basket With This Id {basketId} Is Not Found");
            if (basket.Items.Count == 0)
                return Error.Validation("Basket Is Empty ", $"Can not Create Order WIth Basket {basketId}");

            #endregion


            #region Delivery Method
            if (!basket.DeliveryMethodId.HasValue)
                return Error.Validation("Delivery Method Not Selected", $"Please Select Delivery Method For Basket {basketId}");


            var deliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod, int>()
                                               .GetByIdAsync(basket.DeliveryMethodId.Value, ct);

            if (deliveryMethod == null)
                return Error.NotFound("Delivery Method Not Found", $"Delivery Method With Id {basket.DeliveryMethodId.Value} Not Found");
            basket.ShippingPrice = deliveryMethod.Price;

            #endregion


            #region Products

            var productIds = basket.Items.Select(b => b.Id).ToHashSet();

            var products = (await _unitOfWork.GetRepository<Product, int>()
                              .GetAllAsync(new ProductsWithIdSpecifications(productIds))).ToDictionary(x => x.Id);

            foreach (var basketItem in basket.Items)
            {

                //get the original product Of basketItem from the products List  {Specifications}
                products.TryGetValue(basketItem.Id, out var originalProduct);
                basketItem.Price = originalProduct!.Price;

            }


            #endregion


            var subTotal = basket.Items.Sum(i => i.Price * i.Quantity);
            var amount = (long)((subTotal + basket.ShippingPrice) * 100);


            #region Update Basket With Payment Intent
            PaymentIntentResult paymentIntentResult;
            if (string.IsNullOrWhiteSpace(basket.PaymentIntentId))
                paymentIntentResult = await _paymentGateway.CreatePaymentIntentAsync(amount, _paymentSettings.DefaultCurrency, ct);
            else
                paymentIntentResult = await _paymentGateway.UpdatePaymentIntentAsync(amount, basket.PaymentIntentId, ct);


            basket.PaymentIntentId = paymentIntentResult.PaymentIntentId;
            basket.ClientSecret = paymentIntentResult.ClientSecret;


            await _basketRepository.CreateOrUpdateBasketAsync(basket, null);
            #endregion

            return _mapper.Map<BasketDto>(basket);


        }



        public async Task UpdatePayemntReceivedAsync(string paymentIntentId) //Fake Intent In Case Of Test With CLI
        {
            var existingOrder = await _unitOfWork.GetRepository<Order, Guid>()
                .GetByIdAsync(new OrderWithPaymentIntentSpecifications(paymentIntentId));

            existingOrder.Status = OrderStatus.PaymentReceived;

            _unitOfWork.GetRepository<Order, Guid>().Update(existingOrder);
            await _unitOfWork.SaveChangesAsync();

        }
        public async Task UpdatePayemntFailedAsync(string paymentIntentId)
        {
            var existingOrder = await _unitOfWork.GetRepository<Order, Guid>()
            .GetByIdAsync(new OrderWithPaymentIntentSpecifications(paymentIntentId));

            existingOrder.Status = OrderStatus.PaymentFailed;

            _unitOfWork.GetRepository<Order, Guid>().Update(existingOrder);
            await _unitOfWork.SaveChangesAsync();
        }


    }
}
