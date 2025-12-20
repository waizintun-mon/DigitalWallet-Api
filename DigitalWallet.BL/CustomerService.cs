using DigitalWallet.DA;
using DigitalWallet.DA.Model;
using DigitalWallet.Database.AppDbContextModels;

namespace DigitalWallet.BL
{
    public class CustomerService
    {
        private readonly CustomerDA _customerDA;

        public CustomerService(CustomerDA customerDA)
        {
            _customerDA = customerDA;
        }
        public async Task<List<TblCustomer>> CustomerListsAsync(int PageNo, int PageSize)
        {
            if(PageNo == 0)
            {
                throw new Exception("PageNo cannot be zero");
            }
            if(PageSize ==  0)
            {
                throw new Exception("PageSize cannot be zero");
            }
            var result =await _customerDA.CustomerListsAsync(PageNo, PageSize);
            return result;
        }
      
        public async Task<int> CreateCustomer(CustomerCreateRequestModel request)
        {
            if (request == null)
                throw new Exception("Request cannot be null");

            
            if (string.IsNullOrWhiteSpace(request.FullName))
                throw new Exception("Full name is required");

            if (request.FullName.Length > 100)
                throw new Exception("Full name cannot exceed 100 characters");

           
            if (string.IsNullOrWhiteSpace(request.Email))
                throw new Exception("Email is required");

            try
            {
                var mail = new System.Net.Mail.MailAddress(request.Email);
                if (mail.Address != request.Email)
                    throw new Exception("Invalid email format");
            }
            catch
            {
                throw new Exception("Invalid email format");
            }

            
            if (string.IsNullOrWhiteSpace(request.Phone))
                throw new Exception("Phone number is required");

            if (!request.Phone.All(char.IsDigit))
                throw new Exception("Phone number must contain only digits");

            if (request.Phone.Length < 7 || request.Phone.Length > 15)
                throw new Exception("Phone number must be between 7 and 15 digits");

         
            if (!string.IsNullOrWhiteSpace(request.Address) &&
                request.Address.Length > 250)
                throw new Exception("Address cannot exceed 250 characters");



            
            var result = await _customerDA.CreateCustomer(request);
            return result;
        }
        //public async Task <int> UpdateCustomer (CustomerUpdateRequestModel request)
        //{
        //    if(request.CustomerId == 0)
        //    {
        //        throw new Exception("invalid Id");
        //    }
        //    var result = await _customerDA.UpdateCustomer(request);
        //    return result;
        //}
        public async Task<int> UpdateCustomer(CustomerUpdateRequestModel request)
        {
            if (request == null)
                throw new Exception("Request cannot be null");

          
            if (request.CustomerId <= 0)
                throw new Exception("Invalid customer Id");

            
            if (!string.IsNullOrWhiteSpace(request.FullName))
            {
                if (request.FullName.Length > 100)
                    throw new Exception("Full name cannot exceed 100 characters");
            }

            
            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                try
                {
                    var mail = new System.Net.Mail.MailAddress(request.Email);
                    if (mail.Address != request.Email)
                        throw new Exception("Invalid email format");
                }
                catch
                {
                    throw new Exception("Invalid email format");
                }
            }

            
            if (!string.IsNullOrWhiteSpace(request.Phone))
            {
                if (!request.Phone.All(char.IsDigit))
                    throw new Exception("Phone number must contain only digits");

                if (request.Phone.Length < 7 || request.Phone.Length > 15)
                    throw new Exception("Phone number must be between 7 and 15 digits");
            }

            
            if (!string.IsNullOrWhiteSpace(request.Address) &&
                request.Address.Length > 250)
                throw new Exception("Address cannot exceed 250 characters");

            var result = await _customerDA.UpdateCustomer(request);
            return result;





        }

    }
}
