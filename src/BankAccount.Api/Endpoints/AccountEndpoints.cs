using System.Security.Claims;
using BankAccount.Api.Authentication;
using BankAccount.Api.Dtos;
using BankAccount.Api.Services;
using BankAccount.Application.Repositories;
using BankAccount.Application.Services;
using BankAccount.Application.Services.Abstractions;
using BankAccount.Application.Services.Application;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Http.HttpResults;

namespace BankAccount.Api.Endpoints;

public static class AccountEndpoints
{
    public static void MapAccountEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder accounts = app.MapGroup("/api/accounts");

        accounts.MapPost("", async Task<Results<Created<AccountResponse>, ProblemHttpResult>> (
            CreateAccountRequest request,
            AccountService service,
            CancellationToken cancellationToken) =>
        {
            RequestValidator.Validate(request);
            TransactionResult result = await service.CreateAccountAsync(
                request.Id,
                request.Password,
                cancellationToken);

            return result switch
            {
                TransactionResult.Success => TypedResults.Created(
                    "/api/accounts/me/balance",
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

        accounts.MapPost("/login", async Task<Results<SignInHttpResult, ProblemHttpResult>> (
            LoginRequest request,
            ILoginService service,
            CancellationToken cancellationToken) =>
        {
            RequestValidator.Validate(request);
            LoginResult result = await service.LoginAsync(request.Id, request.Password, cancellationToken);

            return result switch
            {
                LoginResult.Success => TypedResults.SignIn(AccountAuthentication.CreatePrincipal(request.Id)),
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
            .WithDescription("Returns a bearer token after verifying the account credentials.")
            .Produces<AccessTokenResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized);

        RouteGroupBuilder authenticated = accounts.MapGroup("").RequireAuthorization();

        authenticated.MapGet("/me/balance", async Task<Results<Ok<BalanceResponse>, ProblemHttpResult>> (
            ClaimsPrincipal user,
            ITransactionService service,
            CancellationToken cancellationToken) =>
        {
            TransactionResult result = await service.GetBalanceAsync(
                user.GetAccountId(),
                cancellationToken);

            return result switch
            {
                TransactionResult.Balance balance => TypedResults.Ok(
                    new BalanceResponse(balance.Value.Amount)),
                TransactionResult.AccountNotFound => TypedResults.Problem(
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
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status404NotFound);

        authenticated.MapPost("/take", async Task<Results<Ok<OperationResponse>, ProblemHttpResult>> (
            ClaimsPrincipal user,
            MoneyOperationRequest request,
            ITransactionService service,
            CancellationToken cancellationToken) =>
        {
            RequestValidator.Validate(request);
            TransactionResult result = await service.WithdrawAsync(
                user.GetAccountId(),
                request.Amount,
                cancellationToken);

            return result switch
            {
                TransactionResult.Success => TypedResults.Ok(
                    new OperationResponse("Money taken")),
                TransactionResult.InsufficientFunds => TypedResults.Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Insufficient funds"),
                TransactionResult.AccountNotFound => TypedResults.Problem(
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
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status404NotFound);

        authenticated.MapPost("/replenish", async Task<Results<Ok<OperationResponse>, ProblemHttpResult>> (
            ClaimsPrincipal user,
            MoneyOperationRequest request,
            ITransactionService service,
            CancellationToken cancellationToken) =>
        {
            RequestValidator.Validate(request);
            TransactionResult result = await service.DepositAsync(
                user.GetAccountId(),
                request.Amount,
                cancellationToken);

            return result switch
            {
                TransactionResult.Success => TypedResults.Ok(
                    new OperationResponse("Money replenished")),
                TransactionResult.AccountNotFound => TypedResults.Problem(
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
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status404NotFound);

        authenticated.MapGet("/me/history", async Task<Results<Ok<TransactionHistoryResponse>, ProblemHttpResult>> (
            ClaimsPrincipal user,
            ITransactionService service,
            CancellationToken cancellationToken) =>
        {
            TransactionResult result = await service.GetTransactionsAsync(
                user.GetAccountId(),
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
                TransactionResult.AccountNotFound => TypedResults.Problem(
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
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status404NotFound);
    }
}
