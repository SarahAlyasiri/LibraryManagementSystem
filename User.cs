//Class för användare
//här sprar vi info om användarnamn lösenord och namn
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } //användarnamn
    public string Password { get; set; }
    public string Fullname { get; set; }
    public string Roll { get; set; } //Admin eler user

}