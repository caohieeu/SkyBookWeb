using SkyBookWeb.Application.Common;
using SkyBookWeb.Application.Interfaces;
using SkyBookWeb.Core.Entities;
using SkyBookWeb.Core.Interfaces;
using SkyBookWeb.Core.Specifications;
using SkyBookWeb;

namespace SkyBookWeb.Application.Implements
{
    public class OrderService : IOrderService
    {
        private readonly IGenericRepository<OrderHeader, int> _orderRepository;
        private readonly IUnitOfWork _unitOfWork;
        public OrderService(IGenericRepository<OrderHeader, int> orderRepository,
            IUnitOfWork unitOfWork)
        {
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<OrderHeader> CreateOrderAsync(OrderHeader orderHeader)
        {
            if (orderHeader == null)
                return null;

            _orderRepository.Add(orderHeader);
            await _orderRepository.SaveChangeAsync();
            return orderHeader;
        }

        public async Task<IEnumerable<OrderHeader>> GetAllOrderAsync(OrderSpecParams specParams)
        {
            var spec = new OrderSpecification(specParams);
            var orders = await _orderRepository.ListAsync(spec);
            return orders;
        }

        public async Task<OrderHeader> GetOrdersByIdAsync(OrderSpecParams specParams)
        {
            var spec = new OrderSpecification(specParams);
            var order = await _orderRepository.GetEntityWithSpec(spec);
            return order;
        }

        public async Task UpdateAsync(OrderHeader order)
        {
            var orderHeaderExist = await _orderRepository.GetIdAsync(order.Id);

            if(orderHeaderExist != null)
            {
                orderHeaderExist.Name = order.Name;
                orderHeaderExist.PhoneNumber = order.PhoneNumber;
                orderHeaderExist.StreetAddress = order.StreetAddress;
                orderHeaderExist.City = order.City;
                orderHeaderExist.State = order.State;
                orderHeaderExist.PostalCode = order.PostalCode;
                if(!string.IsNullOrEmpty(order.Carrier) && orderHeaderExist.OrderStatus != Constants.StatusShipped)
                {
                    orderHeaderExist.Carrier = order.Carrier;
                }
                if (!string.IsNullOrEmpty(order.TrackingNumber) && orderHeaderExist.OrderStatus != Constants.StatusShipped)
                {
                    orderHeaderExist.TrackingNumber = order.TrackingNumber;
                }
                await _orderRepository.SaveChangeAsync();
            }
        }

        public async Task UpdateStatus(int id, string status, string? carrier = null, string? trackingNumner = null)
        {
            var order = await _orderRepository.GetIdAsync(id);

            if(order == null)
            {
                throw new KeyNotFoundException($"Order {id} not found");
            }

            order.OrderStatus = status;

            if(!string.IsNullOrEmpty(carrier) && !string.IsNullOrEmpty(trackingNumner))
            {
                order.Carrier = carrier;
                order.TrackingNumber = trackingNumner;
            }

            if (status == Constants.StatusShipped)
            {
                order.ShippingDate = DateTime.UtcNow;
            }

            await _orderRepository.SaveChangeAsync();
        }
    }
}
