namespace Entities.Exceptions;

public class BadRequestException : Exception
{
    public static BadRequestException EmailAlreadyExists() 
        => new("Bu email zaten kayıtlı.");
    
    public static BadRequestException InvalidCredentials() 
        => new("Email veya şifre hatalı.");
    
    public static BadRequestException InsufficientBalance() 
        => new("Yetersiz bakiye.");
    
    public static BadRequestException InsufficientProduct(int quantity) 
        => new($"Yeterli ürün yok. Mevcut: {quantity}");

    private BadRequestException(string message) : base(message) { }
}