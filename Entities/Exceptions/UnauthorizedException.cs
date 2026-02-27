namespace Entities.Exceptions;

public class UnauthorizedException : Exception
{
    public static UnauthorizedException Animal() 
        => new("Bu hayvan size ait değil.");
    
    public static UnauthorizedException Product() 
        => new("Bu ürün size ait değil.");

    private UnauthorizedException(string message) : base(message) { }
}