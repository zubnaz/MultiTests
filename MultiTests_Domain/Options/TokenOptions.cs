namespace MultiTests_Domain.Options;

public class TokenOptions
{
    public required string Audience { get; set; }
    public required string Issuer { get; set; }
    public required string SecretKey { get; set; }
    public int LifeTime { get; set; }
}
