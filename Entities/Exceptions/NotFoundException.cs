namespace Entities.Exceptions;

public class NotFoundException : Exception
{
    public static NotFoundException User() 
        => new("Kullanıcı bulunamadı.");
    
    public static NotFoundException Farm() 
        => new("Çiftlik bulunamadı.");
    
    public static NotFoundException Animal() 
        => new("Hayvan bulunamadı.");
    
    public static NotFoundException AnimalType() 
        => new("Hayvan türü bulunamadı.");
    
    public static NotFoundException Product() 
        => new("Bu hayvana ait ürün bulunamadı.");

    private NotFoundException(string message) : base(message) { }
}