namespace Customers.Repositories;

using Customers.Entities;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(Guid id);
    Task<Customer?> GetByPhoneAsync(PhoneNumber phone);
    Task AddAsync(Customer customer);
    Task UpdateAsync(Customer customer);
}
