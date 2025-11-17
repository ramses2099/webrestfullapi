using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using webrestfullapi.domain.Enitities;
using webrestfullapi.domain.Interfaces;

namespace webrestfullapi.application.Queries
{
    public record GetAllProductsQuery() : IRequest<IEnumerable<Product>>;

    public class GetAllCustomersQueryHandler : IRequestHandler<GetAllProductsQuery, IEnumerable<Product>>
    {

        private readonly IProductRepository _productRepository;

        public GetAllCustomersQueryHandler(IProductRepository productRepository)
        {
            this._productRepository = productRepository;
        }


        public async Task<IEnumerable<Product>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
        {
            return await this._productRepository.GetAllProducts();
        }
    }
}
