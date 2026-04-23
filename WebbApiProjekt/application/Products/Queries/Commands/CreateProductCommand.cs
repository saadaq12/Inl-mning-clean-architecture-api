using MediatR;
using domain.Entities;
using domain.Interfaces;

namespace application.Products.Commands;

public record CreateProductCommand(string Name, decimal Price, int CategoryId) : IRequest<int>;

public class CreateProductHandler : IRequestHandler<CreateProductCommand, int>
{
    private readonly IProductRepository _repository;
    public CreateProductHandler(IProductRepository repository) => _repository = repository;

    public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product 
        { 
            Name = request.Name, 
            Price = request.Price, 
            CategoryId = request.CategoryId 
        };
        
        await _repository.AddAsync(product);
        return product.Id;
    }
}