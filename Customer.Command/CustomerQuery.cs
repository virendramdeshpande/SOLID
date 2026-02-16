using MediatR;
using SOLID.Framwork;

namespace Customer.Command
{
    public class CustomerQuery:IRequest<Result<CustomerResult>>
    {
        public string CustId { get; set; }
    }

    public class CustomerResult
    {
        public string CustomerId { get; set; }

        public string CompanyName { get; set; }

        public string ContactName { get; set; }

        public string ContactTitle { get; set; }
    }
}
