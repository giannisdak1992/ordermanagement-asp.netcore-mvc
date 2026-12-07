using OrderManagementApp.Repositories;

namespace OrderManagementApp.Services
{
    public class ApplicationService : IApplicationService
    {

        private readonly IUnitOfWork _unitOfWork;
      


        public ApplicationService(IUnitOfWork unitOfWork )
        {
            _unitOfWork = unitOfWork;
        }

        public CustomerService CustomerService => new(_unitOfWork);

        public OrderItemService OrderItemService => new(_unitOfWork);

        public ProductService ProductService => new(_unitOfWork);

        public StaffService StaffService => new(_unitOfWork);

        public UserService UserService => new(_unitOfWork);

        public OrderService OrderService => new(_unitOfWork);

        public InventoryService InventoryService => new(_unitOfWork);

    }
}
