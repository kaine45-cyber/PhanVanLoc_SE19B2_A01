using PhanVanLocModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PhanVanLocDAL
{
    public class CustomerRepository : InMemoryRepository<Customer>, ICustomerRepository
    {
        public CustomerRepository(List<Customer> list) : base(list) { }

        public Customer? GetByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return null;
            return _items.FirstOrDefault(c => string.Equals(c.EmailAddress, email, StringComparison.OrdinalIgnoreCase) && c.CustomerStatus == 1);
        }

        public IEnumerable<Customer> GetActiveCustomers()
        {
            return _items.Where(c => c.CustomerStatus == 1).ToList();
        }

        public Task<Customer?> GetByEmailAsync(string email)
        {
            return Task.FromResult(GetByEmail(email));
        }
    }
}
