using MediatR;
using domain.Entities;
using domain.Interfaces;

namespace application.Products.Queries;

// Detta är själva "brevet" (Request)
public record GetAllProductsQuery() : IRequest<IEnumerable<Product>>;

// Detta är "personen som läser brevet" (Handler)
public class GetAllProductsHandler : IRequestHandler<GetAllProductsQuery, IEnumerable<Product>>
{
    private readonly IProductRepository _repository;

    public GetAllProductsHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Product>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        return await _repository.GetAllAsync();
    }
}