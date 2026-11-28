namespace CategoryService.Core.Exceptions;

public sealed class CategoryValidationException : Exception
{
    public CategoryValidationException(string message)
        : base(message)
    {
    }
}
