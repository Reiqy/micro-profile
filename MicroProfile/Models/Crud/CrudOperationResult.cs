namespace MicroProfile.Models.Crud;

public abstract record CrudOperationResult;

public record CreatedCrudResult(string Slug) : CrudOperationResult;

public record DeletedCrudResult : CrudOperationResult;

public record NotFoundCrudResult : CrudOperationResult;
