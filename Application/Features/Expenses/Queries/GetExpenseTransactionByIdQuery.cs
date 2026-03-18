

//using Application.Dto.Expenses;
//using Application.Interfaces.UnitOfWorkRepositories;
//using AutoMapper;
//using Domain.Entities.Expenses;
//using MediatR;
//using Shared;

//namespace Application.Features.Expenses.Queries;

//public class GetExpenseTransactionByIdQuery
//    : IRequest<Result<GetExpenseTransactionDto>>
//{
//    public int Id { get; set; }

//    public GetExpenseTransactionByIdQuery(int id)
//    {
//        Id = id;
//    }
//}

//internal class GetExpenseTransactionByIdQueryHandler
//    : IRequestHandler<GetExpenseTransactionByIdQuery, Result<GetExpenseTransactionDto>>
//{
//    private readonly IUnitOfWork _unitOfWork;
//    private readonly IMapper _mapper;

//    public GetExpenseTransactionByIdQueryHandler(
//        IUnitOfWork unitOfWork,
//        IMapper mapper)
//    {
//        _unitOfWork = unitOfWork;
//        _mapper = mapper;
//    }

//    public async Task<Result<GetExpenseTransactionDto>> Handle(
//        GetExpenseTransactionByIdQuery request,
//        CancellationToken cancellationToken)
//    {
//        var entity = await _unitOfWork.Repository<ExpenseTransaction>()
//            .GetByID(request.Id);

//        if (entity == null)
//            return Result<GetExpenseTransactionDto>.BadRequest("Transaction not found");

//        var dto = _mapper.Map<GetExpenseTransactionDto>(entity);

//        return Result<GetExpenseTransactionDto>.Success(dto, "Transaction");
//    }
//}