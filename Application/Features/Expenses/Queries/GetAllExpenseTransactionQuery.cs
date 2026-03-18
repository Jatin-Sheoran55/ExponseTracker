
//using Application.Dto.Expenses;
//using Application.Interfaces.UnitOfWorkRepositories;
//using AutoMapper;
//using Domain.Commons.Enums.Expenses;
//using Domain.Entities.Expenses;
//using MediatR;
//using Microsoft.EntityFrameworkCore;
//using Shared;

//namespace Application.Features.Expenses.Queries;

//public class GetAllExpenseTransactionQuery   : IRequest<PaginatedResult<GetExpenseTransactionDto>>
//{
//    public int PageNumber { get; set; }
//    public int PageSize { get; set; }
//    public DateTime? StartDate { get; set; }
//    public DateTime? EndDate { get; set; }
//    public ExpenseType? ExpenseType { get; set; }

    
//}

//internal class GetAllExpenseTransactionQueryHandler : IRequestHandler<GetAllExpenseTransactionQuery, PaginatedResult<GetExpenseTransactionDto>>
//{
//    private readonly IUnitOfWork _unitOfWork;
//    private readonly IMapper _mapper;

//    public GetAllExpenseTransactionQueryHandler(
//        IUnitOfWork unitOfWork,
//        IMapper mapper)
//    {
//        _unitOfWork = unitOfWork;
//        _mapper = mapper;
//    }

//    public async Task<PaginatedResult<GetExpenseTransactionDto>> Handle(   GetAllExpenseTransactionQuery request,   CancellationToken cancellationToken)
//    {
//        var queryable = _unitOfWork.Repository<ExpenseTransaction>()
//            .Entities
//            //.Include(v => v.ExpenseType)
//            .AsQueryable();

//        if(request.StartDate.HasValue)
//            queryable = queryable.Where(x => x.ExpenseDate >= request.StartDate.Value.ToUniversalTime());
//        if (request.EndDate.HasValue)
//            queryable = queryable.Where(x => x.ExpenseDate <= request.EndDate.Value.ToUniversalTime());

//        if (request.ExpenseType.HasValue)
//            queryable = queryable.Where(x => x.ExpenseType == request.ExpenseType);

       
//        int count = await queryable.CountAsync();
//        if (request.PageNumber > 0 && request.PageSize > 0)
//        {
//            queryable = queryable
//                .Skip((request.PageNumber - 1) * request.PageSize)
//                .Take(request.PageSize);
//        }
//        var list = await queryable.ToListAsync();
//        var map = _mapper.Map<List<GetExpenseTransactionDto>>(list);

//        return PaginatedResult<GetExpenseTransactionDto>
//            .Create(map,count,request.PageNumber, request.PageSize);
//        //int count = await queryable.CountAsync();

//        //if (request.PageNumber > 0 && request.PageSize > 0)
//        //{
//        //    queryable = queryable
//        //        .Skip((request.PageNumber - 1) * request.PageSize)
//        //        .Take(request.PageSize);
//        //}

//        //var list = await queryable.ToListAsync();

//        //var map = _mapper.Map<List<GetExpenseTransactionDto>>(list);

//        //return PaginatedResult<GetExpenseTransactionDto>
//        //    .Create(map, count, request.PageNumber, request.PageSize);
//    }
//}