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

    public record GetProductByProductIdQuery(int ProductId) : IRequest<Product>;

    public class GetProductByProductIdQueryHandler : IRequestHandler<GetProductByProductIdQuery, Product>
    {

        private readonly IProductRepository _productRepository;

        public GetProductByProductIdQueryHandler(IProductRepository productRepository)
        {
            this._productRepository = productRepository;
        }

        public async Task<Product> Handle(GetProductByProductIdQuery request, CancellationToken cancellationToken)
        {
            var result = await this._productRepository.GetProductById(request.ProductId);
            return result;
        }
    }
}
