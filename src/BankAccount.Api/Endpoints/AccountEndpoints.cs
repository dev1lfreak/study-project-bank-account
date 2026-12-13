using BankAccount.Api.Dtos;
using BankAccount.Api.Services;
using BankAccount.Application.Repositories;
using BankAccount.Application.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace BankAccount.Api.Endpoints;

public static class AccountEndpoints
{
    public static void MapAccountEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder accounts = app.MapGroup("/api/accounts");

        accounts.MapPost("", async Task<Results<Created<AccountResponse>, ProblemHttpResult>> (
            CreateAccountRequest request,
            IBankApiService service,
            CancellationToken cancellationToken) =>
        {
            TransactionResult result = await service.CreateAccountAsync(
                request,
                cancellationToken);

            return result switch
            {
                TransactionResult.Success => TypedResults.Created(
                    $"/api/accounts/{request.Id}/balance",
                    new AccountResponse(request.Id)),
                TransactionResult.AlreadyExists => TypedResults.Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Account already exists"),
                TransactionResult.InvalidInput => TypedResults.Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid request"),
                _ => TypedResults.Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Unexpected result"),
            };
        })
            .WithName("CreateAccount")
            .WithSummary("Create a bank account")
            .WithDescription("Creates a new bank account with a positive identifier and password.")
            .Produces<AccountResponse>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status409Conflict);

        accounts.MapPost("/login", async Task<Results<Ok<AccountResponse>, ProblemHttpResult>> (
            LoginRequest request,
            IBankApiService service,
            CancellationToken cancellationToken) =>
        {
            LoginResult result = await service.LoginAsync(request, cancellationToken);

            return result switch
            {
                LoginResult.Success => TypedResults.Ok(new AccountResponse(request.Id)),
                LoginResult.LoginError => TypedResults.Problem(
                    statusCode: StatusCodes.Status401Unauthorized,
                    title: "Invalid credentials"),
                LoginResult.InvalidInput => TypedResults.Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid request"),
                _ => TypedResults.Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Unexpected result"),
            };
        })
            .WithName("Login")
            .WithSummary("Login to a bank account")
            .WithDescription("Checks account identifier and password.")
            .Produces<AccountResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized);

        accounts.MapGet("/{id:long}/balance", async Task<Results<Ok<BalanceResponse>, ProblemHttpResult>> (
            long id,
            [FromHeader(Name = "X-Account-Password")] string? password,
            IBankApiService service,
            CancellationToken cancellationToken) =>
        {
            var request = new LoginRequest
            {
                Id = id,
                Password = password ?? string.Empty,
            };

            TransactionResult result = await service.GetBalanceAsync(
                request,
                cancellationToken);

            return result switch
            {
                TransactionResult.Balance balance => TypedResults.Ok(
                    new BalanceResponse(balance.Amount)),
                TransactionResult.AccountNotFound or TransactionResult.MissingCurrentUser => TypedResults.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Account not found"),
                TransactionResult.InvalidInput => TypedResults.Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid request"),
                _ => TypedResults.Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Unexpected result"),
            };
        })
            .WithName("GetBalance")
            .WithSummary("Get account balance")
            .Produces<BalanceResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound);

        accounts.MapPost("/take", async Task<Results<Ok<OperationResponse>, ProblemHttpResult>> (
            MoneyOperationRequest request,
            IBankApiService service,
            CancellationToken cancellationToken) =>
        {
            TransactionResult result = await service.WithdrawAsync(
                request,
                cancellationToken);

            return result switch
            {
                TransactionResult.Success => TypedResults.Ok(
                    new OperationResponse("Money taken")),
                TransactionResult.InsufficientFunds => TypedResults.Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Insufficient funds"),
                TransactionResult.AccountNotFound or TransactionResult.MissingCurrentUser => TypedResults.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Account not found"),
                TransactionResult.InvalidInput => TypedResults.Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid request"),
                _ => TypedResults.Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Unexpected result"),
            };
        })
            .WithName("Withdraw")
            .WithSummary("Withdraw money from an account")
            .Produces<OperationResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound);

        accounts.MapPost("/replenish", async Task<Results<Ok<OperationResponse>, ProblemHttpResult>> (
            MoneyOperationRequest request,
            IBankApiService service,
            CancellationToken cancellationToken) =>
        {
            TransactionResult result = await service.DepositAsync(
                request,
                cancellationToken);

            return result switch
            {
                TransactionResult.Success => TypedResults.Ok(
                    new OperationResponse("Money replenished")),
                TransactionResult.AccountNotFound or TransactionResult.MissingCurrentUser => TypedResults.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Account not found"),
                TransactionResult.InvalidInput => TypedResults.Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid request"),
                _ => TypedResults.Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Unexpected result"),
            };
        })
            .WithName("Deposit")
            .WithSummary("Deposit money into an account")
            .Produces<OperationResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound);

        accounts.MapGet("/{id:long}/history", async Task<Results<Ok<TransactionHistoryResponse>, ProblemHttpResult>> (
            long id,
            [FromHeader(Name = "X-Account-Password")] string? password,
            IBankApiService service,
            CancellationToken cancellationToken) =>
        {
            var request = new LoginRequest
            {
                Id = id,
                Password = password ?? string.Empty,
            };

            TransactionResult result = await service.GetTransactionsAsync(
                request,
                cancellationToken);

            return result switch
            {
                TransactionResult.TransactionHistory history => TypedResults.Ok(
                    new TransactionHistoryResponse(history.Transactions
                        .Select(transaction => new TransactionResponse(
                            transaction.AccountId,
                            transaction.Operation,
                            transaction.Amount,
                            new DateTimeOffset(transaction.CreatedAt)))
                        .ToList())),
                TransactionResult.AccountNotFound or TransactionResult.MissingCurrentUser => TypedResults.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Account not found"),
                TransactionResult.InvalidInput => TypedResults.Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid request"),
                _ => TypedResults.Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Unexpected result"),
            };
        })
            .WithName("GetTransactions")
            .WithSummary("Get account transaction history")
            .Produces<TransactionHistoryResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound);
    }
}
