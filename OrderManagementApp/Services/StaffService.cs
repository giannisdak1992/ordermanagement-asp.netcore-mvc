using AutoMapper;
using OrderManagementApp.Core.Enums;
using OrderManagementApp.Data;
using OrderManagementApp.DTO;
using OrderManagementApp.Exceptions;
using OrderManagementApp.Repositories;
using OrderManagementApp.Security;
using Serilog;

namespace OrderManagementApp.Services
{
    public class StaffService : IStaffService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<StaffService> _logger = new LoggerFactory().AddSerilog().CreateLogger<StaffService>();

        public StaffService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        /// <summary>
        /// Creates a new Staff user.
        /// This method:
        /// 1. validates input
        /// 2. creates a User with Staff role
        /// 3. encrypts password
        /// 4. creates a Staff entity
        /// 5. persists both in a single transaction
        /// </summary>
        public async Task<Staff> SignupUserStaffAsync(StaffSignupDTO request)
        {
            // validation
            if (request == null)
                throw new InvalidArgumentException("Staff", "Signup data is required");

           // extract user entity from DTO
            var user = ExtractUser(request);

            // username must be unique
            if (await _unitOfWork.UserRepository.GetByUsernameAsync(user.Username) != null)
                throw new EntityAlreadyExistsException(
                    "User",
                    $"User with username {user.Username} already exists"
                );

            //encrypt password before persisting
            user.Password = EncryptionUtil.Encrypt(user.Password);

            // creating staff user and associating it with user
            var staff = ExtractStaff(request);
            staff.User = user;

            await _unitOfWork.UserRepository.AddAsync(user);
            await _unitOfWork.StaffRepository.AddAsync(staff);

            await _unitOfWork.SaveAsync();

            _logger.LogInformation("Staff {Username} signed up", user.Username);

            return staff;
        }

        /// <summary>
        /// Maps signup DTO to User entity.
        /// staff role is enforced here.
        /// </summary>
        private User ExtractUser(StaffSignupDTO signupDTO)
        {
            return new User
            {
                Username = signupDTO.Username!,
                Password = signupDTO.Password!,
                Email = signupDTO.Email!,
                Firstname = signupDTO.Firstname!,
                Lastname = signupDTO.Lastname!,
                UserRole = UserRole.Staff
            };
        }

        /// <summary>
        /// Maps signup DTO to Staff entity.
        /// </summary>
        private Staff ExtractStaff(StaffSignupDTO signupDTO)
        {
            return new Staff
            {
                IsActive = signupDTO.IsActive
            };
        }

        /// <summary>
        /// returns all active staff members.
        /// Used mainly for admin operations 
        /// </summary>
        public async Task<IEnumerable<Staff>> GetAllActiveStaffAsync()
        {
           List<Staff> staff = new List<Staff>();
            try
            {
                staff = await _unitOfWork.StaffRepository.GetAllActiveStaffAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError("{Message}{Exception}", ex.Message, ex.StackTrace);
                throw;
            }

            return staff;
        }

        /// <summary>
        /// returns all orders assigned to a specific staff member.
        /// validates staff existence before retrieving orders.
        /// </summary>
        public async Task<IEnumerable<Order>> GetStaffOrdersAsync(int staffId)
        {
            try
            {
                // validates that staff exists
                var staff = await _unitOfWork.StaffRepository.GetAsync(staffId);
                if (staff == null)
                    throw new EntityNotFoundException("Staff", $"Staff with id {staffId} was not found");

                var orders = await _unitOfWork.StaffRepository.GetStaffOrdersAsync(staffId);
                return orders;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving orders for staff {StaffId}", staffId);
                throw;
            }
        }

        public async Task<int> GetTotalStaffCountAsync()
        {
            return await _unitOfWork.StaffRepository.GetCountAsync();
        }

    }
}
