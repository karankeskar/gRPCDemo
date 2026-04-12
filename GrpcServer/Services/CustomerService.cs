using Grpc.Core;

namespace GrpcServer.Services
{
    public class CustomerService : Customer.CustomerBase
    {
        private readonly ILogger<CustomerService> _logger;
        public CustomerService(ILogger<CustomerService> logger)
        {
            _logger = logger;
        }
        public override Task<CustomerModel> GetCustomerInfo(CustomerLookupModel request, ServerCallContext context)
        {
            CustomerModel output = new CustomerModel();
            if(request.UserId == 1)
            {
                output.FirstName = "Jamie";
                output.LastName = "Smith";
            }
            else if(request.UserId == 2)
            {
                output.FirstName = "Jane";
                output.LastName = "Doe";
            }
            else
            {
                output.FirstName = "Greg";
                output.LastName = "Thomas";
            }
            return Task.FromResult(output);
        }

        public override async Task GetNewCustomers(
            NewCustomerRequest request, 
            IServerStreamWriter<CustomerModel> responseStream, 
            ServerCallContext context)
        {
            List<CustomerModel> customers = new List<CustomerModel>
            {
                new CustomerModel
                {
                    FirstName="Karan",
                    LastName="Keskar",
                    EmailAddress = "karan@karankeskar.com",
                    Age=41,
                    IsAlive=true
                },
                new CustomerModel
                {
                    FirstName="Karan2",
                    LastName="Keskar2",
                    EmailAddress = "karan2@karankeskar.com",
                    Age=41,
                    IsAlive=true
                },
                new CustomerModel
                {
                    FirstName="Karan3",
                    LastName="Keskar3",
                    EmailAddress = "karan3@karankeskar.com",
                    Age=141,
                    IsAlive=false
                },

            };
            
            foreach (var cust in customers)
            {
                await responseStream.WriteAsync(cust); // No return value, this is a task of a type until this is complete
            }
        }
    
    }
    
}