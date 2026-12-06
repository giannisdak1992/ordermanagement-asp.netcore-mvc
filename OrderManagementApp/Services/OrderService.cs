using AutoMapper;
using OrderManagementApp.Core.Filters;
using OrderManagementApp.Data;
using OrderManagementApp.DTO;
using OrderManagementApp.Exceptions;
using OrderManagementApp.Repositories;
using Serilog;

namespace OrderManagementApp.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<OrderService> _logger = new LoggerFactory().AddSerilog().CreateLogger<OrderService>();
        public OrderService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        /// <summary>
        /// Creates a new order for a specific customer.
        /// Validates products, stock availability and builds OrderItems.
        /// </summary>
        public async Task<Order> CreateOrderAsync(int userId, OrderCreateDTO dto)
        {
            // an order must contain at least one item
            if (dto.Items == null || !dto.Items.Any())
                throw new EntityNotFoundException("Order","Order must contain at least one item");
            var customer = await _unitOfWork.CustomerRepository.GetByUserIdAsync(userId);
            if (customer == null)
                throw new EntityNotFoundException("Customer", $"No customer profile matches with user {userId}");
            var order = new Order
            {
                CustomerId = customer.Id,
                OrderDate = DateTime.UtcNow,
                OrderItems = new List<OrderItem>()
            };

            await using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                foreach (var item in dto.Items)
                {
                    if (item.Quantity <= 0)
                        throw new InvalidArgumentException("Quantity", "Quantity must be at least 1");
                    
                    //confirms that product exists
                    var product = await _unitOfWork.ProductRepository.GetAsync(item.ProductId);
                    if (product == null)
                        throw new EntityNotFoundException("Product", $"Product with id {item.ProductId} not found");
                    //check and decrease stock in a single atomic statement (prevent overselling)
                    var stockDecreased = await _unitOfWork.InventoryRepository
                        .TryDecreaseStockAtomicAsync(item.ProductId, item.Quantity);

                    if (!stockDecreased)
                        throw new InvalidArgumentException("Stock", $"Not enough stock for product {product.Description}");

                    order.OrderItems.Add(new OrderItem
                    {
                        ProductId = product.Id,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price
                    });
                }

                await _unitOfWork.OrderRepository.AddAsync(order);
                await _unitOfWork.SaveAsync();

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                // undo any stock decreases made so far
                await transaction.RollbackAsync();
                _logger.LogWarning("Order creation for user {UserId} failed and was rolled back: {Message}", userId, ex.Message);
                throw;
            }

            return order;
        }

        /// <summary>
        /// Fetch a single order according to its Id
        /// Throws exception if the order does not exist.
        /// </summary>
        public async Task<Order?> GetOrderByIdAsync(int orderId)
        {
            try
            {
                var order = await _unitOfWork.OrderRepository.GetAsync(orderId);
                if (order == null)
                    throw new EntityNotFoundException("Order", $"order with {orderId} was not found");
                return order;
            }
            catch (Exception ex)
            {
                _logger.LogError("{Message}{Exception}", ex.Message, ex.StackTrace);
                throw;
            }
            
        }

        /// <summary>
        /// Fetch all orders that belong to a specific customer with Id equal to  userId.
        /// </summary>
        public async Task<List<Order>> GetOrdersByCustomerAsync(int userId)
        {
            try
            {
                var customer = await _unitOfWork.CustomerRepository.GetByUserIdAsync(userId);
                if (customer == null)
                    return new List<Order>();
                var orders = await _unitOfWork.CustomerRepository.GetCustomerOrdersAsync(customer.Id);
                if (orders == null)
                {
                    throw new EntityNotFoundException("Customer's Orders", $"Customer with ID {userId} have 0 orders");
                }
                return orders;
            }
            catch (Exception ex)
            {
                _logger.LogError("{Message}{Exception}", ex.Message, ex.StackTrace);
                throw;
            }
        }


        /// <summary>
        ///  Fetch all orders with related entities (Admin view).
        /// </summary>
        public async Task<List<Order>> GetAllOrdersAsync()
        {
            return await _unitOfWork.OrderRepository.GetAllWithDetailsAsync();
        }

        /// <summary>
        /// Assigns an order to a staff member.
        /// Validates both order and staff existence.
        /// </summary>
        public async Task AssignOrderToStaffAsync(int orderId, int staffId)
        {
            // confirms that order exists
            var order = await _unitOfWork.OrderRepository.GetAsync(orderId);
            if (order == null)
                throw new EntityNotFoundException("Order", "Order not found");

            //confirms that staff exists
            var staff = await _unitOfWork.StaffRepository.GetAsync(staffId);
            if (staff == null)
                throw new EntityNotFoundException("Staff", "Staff not found");

            //assign order to staff
            order.StaffId = staffId;

            await _unitOfWork.SaveAsync();
        }

        /// <summary>
        /// fetch all orders assigned to a staff member 
        /// </summary>
        public async Task<List<Order>> GetOrdersByStaffAsync(int userId)
        {
            var orders = await _unitOfWork.OrderRepository.GetOrdersByStaffAsync(userId);

            if(!orders.Any())
                return new List<Order>();
            return orders;
        }
        /// <summary>
        /// searching orders using filters 
        /// </summary>
        public async Task<List<Order>> SearchOrdersAsync(OrderSearchDTO filters)
        {
            return await _unitOfWork.OrderRepository.SearchOrdersAsync(filters);
        }

        /// <summary>
        /// returns the total number of orders
        /// </summary>
        public async Task<int> GetTotalOrdersCountAsync()
        {
            return await _unitOfWork.OrderRepository.GetCountAsync();
        }

        /// <summary>
        /// calculating the total revenue based on order items.
        /// </summary>
        public async Task<decimal> GetTotalRevenueAsync()
        {
            return await _unitOfWork.OrderRepository.GetTotalRevenueAsync();
        }
    }
}
