namespace BankAccountApi;

internal static class EnvVars
{
    public static string GetRequired(string name)
    {
        var value = Environment.GetEnvironmentVariable(name);
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException(
                $"Variável de ambiente '{name}' não definida. Copie .env.example para .env e configure os valores.");
        }

        return value;
    }

    public static string ConnectionString =>
        $"Server={GetRequired("DB_SERVER")};" +
        $"Database={GetRequired("DB_NAME")};" +
        $"User Id={GetRequired("DB_USER")};" +
        $"Password={GetRequired("DB_PASSWORD")};" +
        "Encrypt=True;TrustServerCertificate=True;";

    public static string JwtKey => GetRequired("JWT_KEY");

    public static string JwtIssuer => GetRequired("JWT_ISSUER");

    public static string JwtAudience => GetRequired("JWT_AUDIENCE");
}
