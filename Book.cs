//klass som representerar en bok i bibliotetktsystem
public class Book
{
    public int Id { get; set; } //unikt ID för boken
    public string Title { get; set; } = ""; //books titel
    public string Author { get; set; } = ""; //fortfatarens namn
    public string ISBN { get; set; } = ""; //unik kod för boken
    public bool Available { get; set; } // om boken tillgänglig at lånas
}