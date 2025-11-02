namespace AgendaApi.Dtos;

public record HelloRequest(string Name);
public record HelloResponse(string Message, DateTime Utc);