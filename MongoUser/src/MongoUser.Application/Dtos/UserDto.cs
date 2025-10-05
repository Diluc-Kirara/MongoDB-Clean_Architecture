namespace MongoUser.Application.Dtos;

public class UserDto
{
    public long Id { get; set; }
    public string NickName { get; set; }
    public string Password { get; set; }
    public string Email { get; set; } = null!;
}
