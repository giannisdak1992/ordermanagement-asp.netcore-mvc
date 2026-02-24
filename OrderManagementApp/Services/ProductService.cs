using AutoMapper;
using OrderManagementApp.Data;
using OrderManagementApp.DTO;
using OrderManagementApp.Exceptions;
using OrderManagementApp.Models;
using OrderManagementApp.Repositories;
using Serilog;

namespace OrderManagementApp.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<ProductService> _logger = new LoggerFactory().AddSerilog().CreateLogger<ProductService>();

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        /// <summary>
        /// creating a new product.
        /// ensures that no other product with the same description already exists.
        /// </summary>
        public async Task<Product?> CreateProductAsync(ProductCreateDTO productDto)
        {
            var newProduct = new Product
            {
                Description = productDto.Description!,
                Price = productDto.Price
            };
            try
            {
                // product description must be unique
                var existingProduct = await _unitOfWork.ProductRepository
                    .GetProductByDescriptionAsync(productDto.Description!);

                if (existingProduct != null)
                {
                    throw new EntityAlreadyExistsException(
                        "Product",
                        $"Product with description '{existingProduct.Description}' already exists.");
                }

                await _unitOfWork.ProductRepository.AddAsync(newProduct);
                await _unitOfWork.SaveAsync();

                _logger.LogInformation("Product '{Description}' created successfully.", newProduct.Description);

            }
            catch (Exception ex)
            {
                _logger.LogError("{Message} {Exception}", ex.Message, ex.StackTrace);
                throw;
            }

            return newProduct;

        }

        /// <summary>
        /// retrieves a product by its id
        /// throws exception if product does not exist
        /// </summary>
        public async Task<Product?> GetProductByIdAsync(int id)
        {
            Product? product = null!;

            try
            {
                product = await _unitOfWork.ProductRepository.GetAsync(id);
                if (product == null)
                    throw new EntityNotFoundException(
                        "Product",
                        $"Product with id {id} not found"
                    );
            }

            catch (Exception ex)
            {
                _logger.LogError("{Message}{Exception}", ex.Message, ex.StackTrace);
                throw;

            }

            return product;
        }

        /// <summary>
        /// fetching a product along with its available stock using description.
        /// used when product selection depends on inventory.
        /// </summary>
        public async Task<(Product product, int stock)?> GetProductWithStockAsync(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                throw new InvalidArgumentException(
                    "Product",
                    "Description is required." 
                );
            }


            (Product product, int stock)? productWithStock = null;

            try
            {
                productWithStock = await _unitOfWork.ProductRepository
                    .GetProductWithStockByDescription(description);
                if (productWithStock == null)
                    throw new EntityNotFoundException(
                        "Product",
                        $"Product '{description}' not found"
                    );
            }
            catch (Exception ex)
            {
                _logger.LogError("{Message}{Exception}", ex.Message, ex.StackTrace);
                throw;
            }

            
            return productWithStock.Value;
        }

        /// <summary>
        /// returns a list of products that have available stock.
        /// used mainly for order creation dropdowns.
        /// </summary>
        public async Task<List<ProductSelectDTO>> GetAvailableProductsAsync()
        {
            var inventories = await _unitOfWork.InventoryRepository.GetAvailableProductsAsync();

            // manual mapping
            return inventories.Select(i => new ProductSelectDTO
            {
                ProductId = i.ProductId,
                Description = i.Product!.Description,
                Price = i.Product.Price,
                AvailableStock = i.Stock
            }).ToList();
        }

    }

}
