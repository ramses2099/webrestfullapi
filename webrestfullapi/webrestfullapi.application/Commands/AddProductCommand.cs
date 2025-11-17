using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using webrestfullapi.domain.Enitities;
using webrestfullapi.domain.Interfaces;

namespace webrestfullapi.application.Commands
{
    public record AddProductCommand(Product produt) : IRequest<Product>;
    public class AddProductCommandHandler : IRequestHandler<AddProductCommand, Product>
    {
        private readonly IProductRepository _productRepository;

        public AddProductCommandHandler(IProductRepository productRepository)
        {
            this._productRepository = productRepository;
        }

        public async Task<Product> Handle(AddProductCommand request, CancellationToken cancellationToken)
        {
            return await this._productRepository.AddProduct(request.produt);
        }

    }
}
