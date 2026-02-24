using AutoMapper;
using OrderManagementApp.Core.Enums;
using OrderManagementApp.Data;
using OrderManagementApp.DTO;
using OrderManagementApp.Exceptions;
using OrderManagementApp.Models;
using OrderManagementApp.Repositories;
using OrderManagementApp.Security;
using Serilog;

namespace OrderManagementApp.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CustomerService> _logger = new LoggerFactory().AddSerilog().CreateLogger<CustomerService>();
        public CustomerService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        /// <summary>
        /// returns paginated list of users with customer role
        /// </summary>
        
        public async Task<PaginatedResult<User>> GetPaginatedUsersCustomersAsync(int pageNumber, int pageSize)
        {
            PaginatedResult<User> usersCustomers = new();
            try
            {
                usersCustomers = await _unitOfWork.CustomerRepository.GetPaginatedUsersCustomersAsync(pageNumber, pageSize);
               _logger.LogInformation("{Message}", "All customers returned");

            }
            catch (Exception ex)
            {
                _logger.LogError("{Message}{Exception}", ex.Message, ex.StackTrace);

            }
            return usersCustomers;
        }


        /// <summary>
        /// fetch a customer by their afm
        /// </summary>
       
        public async Task<Customer?> GetCustomerByAfmAsync(string afm)
        {
            return await _unitOfWork.CustomerRepository.GetByAfmAsync(afm);
        }

        /// <summary>
        /// returns the total number of customers
        /// </summary>
      
        public async Task<int> GetCustomerCountAsync()
        {
            return await _unitOfWork.CustomerRepository.GetCountAsync();
        }

        /// <summary>
        /// registers a new customer
        /// creates both User and Customer entities and links them
        /// </summary>
      
        public async Task SignupUserCustomerAsync(CustomerSignupDTO request)
        {
            Customer customer;
            User user;

            try
            {
                //extracts user from DTO and begins to compare if the user entity already exists
                user = ExtractUser(request);
                // checks if the username already exists
                User? existingUser = await _unitOfWork.UserRepository.GetByUsernameAsync(user.Username);

                if (existingUser != null)
                {
                    throw new EntityAlreadyExistsException("User", "User with username " +
                        existingUser.Username + " already exists");
                }

                //encryption before adding user entity
                user.Password = EncryptionUtil.Encrypt(user.Password);
                // adding user entity to db context
                await _unitOfWork.UserRepository.AddAsync(user);

                // extract customer from dto and begins to check if the customer already exists
                customer = ExtractCustomer(request);

                // check if the afm already exists
                if (await _unitOfWork.CustomerRepository.GetByAfmAsync(customer.Afm) is not null)
                {
                    throw new EntityAlreadyExistsException("Customer", "Customer with afm " +
                        customer.Afm + " already exists");
                }

                // adding customer entity to db context
                await _unitOfWork.CustomerRepository.AddAsync(customer);

                // apply relationship to both entities
                user.Customer = customer;

                // customer.User = user

                // commit the transactions
                await _unitOfWork.SaveAsync();
                _logger.LogInformation("{Message}", "Customer: " + customer + " signed up successfully");  

            }

            catch (Exception ex)
            {
                _logger.LogError("{Message}{Exception}", ex.Message, ex.StackTrace);
                throw;
            }
        }
        /// <summary>
        /// mapping signupDTO to User Entity to check if the user exists
        /// </summary>
        
        private User ExtractUser(CustomerSignupDTO signupDTO)
        {
            return new User()
            {
                Username = signupDTO.Username!,
                Password = signupDTO.Password!,
                Email = signupDTO.Email!,
                Firstname = signupDTO.Firstname!,
                Lastname = signupDTO.Lastname!,
                UserRole = UserRole.Customer
            };
        }

        /// <summary>
        /// mapping signupDTO to check if the customer exists
        /// </summary>
       
        private Customer ExtractCustomer(CustomerSignupDTO signupDTO)
        {
            return new Customer()
            {
                PhoneNumber = signupDTO.PhoneNumber!,
                Address = signupDTO.Address!,
                Afm = signupDTO.Afm!,
                City = signupDTO.City!,
            };

        }
        /// <summary>
        /// returns the total number of customers
        /// </summary>
       
        public async Task<int> GetTotalCustomersCountAsync()
        {
            return await _unitOfWork.CustomerRepository.GetCountAsync();
        }

    }
 }
