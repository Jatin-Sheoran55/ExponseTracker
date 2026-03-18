

using Application.Common.Mappings.Commons;
using Application.Dto.Sales;
using Application.Features.Tables.Command;
using Application.Interfaces.UnitOfWorkRepositories;
using Domain.Commons.Enums.Sales;
using Domain.Entities;
using Domain.Entities.Products;
using Domain.Entities.Sales;
using MediatR;
using Shared;

namespace Application.Features.Sales.Command;

public class CreateSaleCommand : IRequest<Result<string>>, ICreateMapFrom<Sale>
{
    public int? TableId { get; set; }
    public string UserId { get; set; }

    public decimal Discount { get; set; }

    public List<CreateSaleProductDto> Products { get; set; }
    public List<CreateSalePaymentDto> Payments { get; set; }
}

public class CreateSaleProductDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class CreateSalePaymentDto
{
    public PaymentMethod PaymentMethod { get; set; }
    public decimal Amount { get; set; }
}

internal class CreateSaleCommandHandler : IRequestHandler<CreateSaleCommand, Result<string>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateSaleCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<string>> Handle(CreateSaleCommand request, CancellationToken cancellationToken)
    {
   
        var products = await _unitOfWork
            .Repository<Product>()
            .GetAll();

        decimal totalAmount = 0;

        foreach (var item in request.Products)
        {
            var product = products
                .FirstOrDefault(x => x.Id == item.ProductId);

            if (product == null)
                return Result<string>.BadRequest($"Product not found with Id {item.ProductId}");

            totalAmount += product.Price * item.Quantity;
        }

        var netAmount = totalAmount - request.Discount;

       
        var sale = new Sale
        {
            TableId = request.TableId,
            UserId = request.UserId,
            Amount = totalAmount,
            Discount = request.Discount,
            NetAmount = netAmount,
            IsCompleted = false,
        };

        await _unitOfWork.Repository<Sale>().AddAsync(sale);
        await _unitOfWork.Save(cancellationToken);

        
        foreach (var item in request.Products)
        {
            var saleProduct = new SaleProduct
            {
                SaleId = sale.Id,
                ProductId = item.ProductId,
                Quantity = item.Quantity
            };

            await _unitOfWork.Repository<SaleProduct>().AddAsync(saleProduct);
        }

       
        foreach (var payment in request.Payments)
        {
            var salePayment = new SalePayment
            {
                SaleId = sale.Id,
                PaymentMethod = payment.PaymentMethod,
                Amount = payment.Amount,
                Status = PaymentStatus.Success
            };

            await _unitOfWork.Repository<SalePayment>().AddAsync(salePayment);
        }

        await _unitOfWork.Save(cancellationToken);

        return Result<string>.Success("Sale Created Successfully");
    }
}