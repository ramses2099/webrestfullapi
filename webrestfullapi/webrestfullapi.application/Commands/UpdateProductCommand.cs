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

    public record UpdateProductCommand(int ProductId, Product Product): IRequest<Product>;

    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Product>
    {

        private readonly IProductRepository _productRepository;

        public UpdateProductCommandHandler(IProductRepository productRepository)
        {
            this._productRepository = productRepository;
        }

        public async Task<Product> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            return await this._productRepository.UpdateProduct(request.ProductId, request.Product);
        }
    }
}
