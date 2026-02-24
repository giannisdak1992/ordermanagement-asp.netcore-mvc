using AutoMapper;
using OrderManagementApp.Repositories;

namespace OrderManagementApp.Services
{
    public class ApplicationService : IApplicationService
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
      


        public ApplicationService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public CustomerService CustomerService => new(_unitOfWork, _mapper);

        public OrderItemService OrderItemService => new(_unitOfWork, _mapper);

        public ProductService ProductService => new(_unitOfWork, _mapper);

        public StaffService StaffService => new(_unitOfWork, _mapper);

        public UserService UserService => new(_unitOfWork, _mapper);

        public OrderService OrderService => new(_unitOfWork, _mapper);

        public InventoryService InventoryService => new(_unitOfWork, _mapper);

    }
}
