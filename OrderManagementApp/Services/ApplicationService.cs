using OrderManagementApp.Repositories;

namespace OrderManagementApp.Services
{
    public class ApplicationService : IApplicationService
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggerFactory _loggerFactory;
        public ApplicationService(IUnitOfWork unitOfWork, ILoggerFactory loggerFactory )
        {
            _unitOfWork = unitOfWork;
            _loggerFactory = loggerFactory;
        }

        public CustomerService CustomerService => new(_unitOfWork, _loggerFactory.CreateLogger<CustomerService>());

        public OrderItemService OrderItemService => new(_unitOfWork, _loggerFactory.CreateLogger<OrderItemService>());

        public ProductService ProductService => new(_unitOfWork, _loggerFactory.CreateLogger<ProductService>());

        public StaffService StaffService => new(_unitOfWork,_loggerFactory.CreateLogger<StaffService>());

        public UserService UserService => new(_unitOfWork, _loggerFactory.CreateLogger<UserService>());

        public OrderService OrderService => new(_unitOfWork, _loggerFactory.CreateLogger<OrderService>());

        public InventoryService InventoryService => new(_unitOfWork, _loggerFactory.CreateLogger<InventoryService>());

    }
}
