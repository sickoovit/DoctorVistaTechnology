
namespace Customers.Repositories;

public class CustomerRepository : ICustomerRepository
{
    public Task AddAsync(Customer customer)
    {
        throw new NotImplementedException();
    }

    public Task<Customer?> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<Customer?> GetByPhoneAsync(PhoneNumber phone)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(Customer customer)
    {
        throw new NotImplementedException();
    }
}