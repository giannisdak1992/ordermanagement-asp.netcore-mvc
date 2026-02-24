using AutoMapper;
using OrderManagementApp.Core.Filters;
using OrderManagementApp.Data;
using OrderManagementApp.DTO;
using OrderManagementApp.Models;
using OrderManagementApp.Repositories;
using Serilog;
using System.Linq.Expressions;

namespace OrderManagementApp.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UserService> _logger = new LoggerFactory().AddSerilog().CreateLogger<UserService>();

        public UserService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        /// <summary>
        /// returns a paginated list of users applying optional filters.
        /// 1. builds dynamic predicates
        /// 2. delegates filtering and pagination to repository
        /// </summary>
    
        public async Task<PaginatedResult<User>> GetAllUsersFilteredPaginatedAsync(int pageNumber, int pageSize, UserFiltersDTO filters)
        {
            // ensures that filters object is always initialized
            if (filters == null)
            {
                filters = new UserFiltersDTO();
            }

            // dynamic predicate list for optional filtering
            var predicates = new List<Expression<Func<User, bool>>>();

            // filter by username
            if (!string.IsNullOrWhiteSpace(filters.Username))
                predicates.Add(u => u.Username.Contains(filters.Username));

            // filter by email
            if (!string.IsNullOrWhiteSpace(filters.Email))
                predicates.Add(u => u.Email.Contains(filters.Email));

            // filter by role
            if (filters.UserRole.HasValue)
                predicates.Add(u => u.UserRole == filters.UserRole);

            // delegate filtering and pagination to repository
            return await _unitOfWork.UserRepository
                .GetAllUsersFilteredPaginatedAsync(pageNumber, pageSize, predicates);
        }

        /// <summary>
        /// fetch a user by their username
        /// used internally for validation
        /// </summary>
        
        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            User? user = null!;

            try
            {
                user = await _unitOfWork.UserRepository.GetByUsernameAsync(username);

            }

            catch (Exception e)
            {
                _logger.LogError("{Message}{Exception}", e.Message, e.StackTrace);
            }

            return user;
        }
        /// <summary>
        /// 1. verifies user credentials and returns the authenticated user.
        /// 2. used during login process
        /// 3. password verification is handled inside repository
        /// </summary>
       
        public async Task<User?> VerifyAndGetUserAsync(UserLoginDTO credentials)
        {
            User? user;

            try 
            {
                user = await _unitOfWork.UserRepository.GetUserAsync(credentials.UserName!, credentials.Password!);
                _logger.LogInformation("{Message}", "User: " + user?.Username + " found and returned.");

            }

            catch (Exception ex)
            {
                _logger.LogError("{Message}{Exception}", ex.Message, ex.StackTrace);
                throw;
            }

            return user;
        }
    }
}
