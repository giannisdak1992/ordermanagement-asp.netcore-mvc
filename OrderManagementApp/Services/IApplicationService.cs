namespace OrderManagementApp.Services
{
    public interface IApplicationService
    {
        CustomerService CustomerService { get; }
        OrderItemService OrderItemService { get; }
        ProductService ProductService { get; }
        StaffService StaffService { get; }
        OrderService OrderService { get; }
        UserService UserService { get; }


    }
}
