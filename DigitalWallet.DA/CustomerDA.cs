using DigitalWallet.DA.Model;
using DigitalWallet.Database.AppDbContextModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace DigitalWallet.DA
{
    public class CustomerDA
    {
        private readonly AppDbContext _db;

        public CustomerDA(AppDbContext db)
        {
            _db = db;
        }
        private IQueryable<TblCustomer> CustomerQuery()
        {
            var query = _db.TblCustomers.Where(x => x.IsDelete == false);
            return query;
        }   
        public async Task<List<TblCustomer>> CustomerListsAsync(int PageNo,int PageSize)
        {
            var lst = await CustomerQuery().Skip((PageNo -1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            return lst;
        }
        public async Task<int> CreateCustomer(CustomerCreateRequestModel request)
        {
            bool emailExists = await _db.TblCustomers
                 .AnyAsync(x => x.Email == request.Email);

            if (emailExists)
                throw new Exception("Email already exists");

            // Check if Phone already exists
            bool phoneExists = await _db.TblCustomers
                .AnyAsync(x => x.Phone == request.Phone);

            if (phoneExists)
                throw new Exception("Phone already exists");

            var customer = new TblCustomer()
            {
                FullName = request.FullName,
                Email = request.Email,
                Address = request.Address,
                CreatedAt = DateTime.UtcNow,
                Phone = request.Phone,
            };
            var newCustomer = await _db.TblCustomers.AddAsync(customer);
            var result = await _db.SaveChangesAsync();
            return result ;
        }
        public async Task<int> UpdateCustomer (CustomerUpdateRequestModel request)
        {
            var updateCustomer = await CustomerQuery().FirstOrDefaultAsync(x => x.CustomerId == request.CustomerId);
            if(updateCustomer is null)
            {
                throw new Exception("No data found");
               
            }
            updateCustomer.CustomerId = request.CustomerId;
            updateCustomer.FullName = request.FullName;
            updateCustomer.Email = request.Email;
            updateCustomer.Address = request.Address;
            updateCustomer.Phone = request.Phone;
            var result = await _db.SaveChangesAsync();
            return result;

        }
    }
}
