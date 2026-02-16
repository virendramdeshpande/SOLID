using Customer.Command;
using MediatR;
using Repositories.Models;
using SOLID.Framwork;

namespace Customer.QueryHandler
{
    // Command handler for creating a product
    public class CustomerQueryHandle : IRequestHandler<CustomerQuery, Result<CustomerResult>>
    {
        public NorthwindContext _northwindContext;
       public CustomerQueryHandle(NorthwindContext northwindContext )
        {
            _northwindContext = northwindContext;
        }
        public async Task<Result<CustomerResult>> Handle(CustomerQuery request, CancellationToken cancellationToken)
        {
         
               Result<CustomerResult> obj = new Result<CustomerResult>();

            obj.isSuccessful = true;
            obj.exception = null;
            obj.data  = new CustomerResult
            {
                CustomerId = "ALFKI",
                CompanyName = "Alfreds Futterkiste",
                ContactName = "Maria Anders",
                ContactTitle = "Sales Representative"
            };
            return  obj;

        }
    }



}
