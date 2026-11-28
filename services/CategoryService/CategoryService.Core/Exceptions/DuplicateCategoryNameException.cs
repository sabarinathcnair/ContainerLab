namespace CategoryService.Core.Exceptions;

public sealed class DuplicateCategoryNameException : Exception
{
    public DuplicateCategoryNameException(string name)
        : base($"A category named '{name}' already exists.")
    {
    }
}
