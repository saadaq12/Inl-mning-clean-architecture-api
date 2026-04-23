using MediatR;
using domain.Interfaces;

namespace application.Products.Commands;

// Vi behöver bara ID:t för att veta vad som ska raderas
public record DeleteProductCommand(int Id) : IRequest<bool>;

public class DeleteProductHandler : IRequestHandler<DeleteProductCommand, bool>
{
    private readonly IProductRepository _repository;
    public DeleteProductHandler(IProductRepository repository) => _repository = repository;

    public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(request.Id);
        if (product == null) return false;

        await _repository.DeleteAsync(request.Id);
        return true;
    }
}