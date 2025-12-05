using System;
   
//klass som representerar ett loan i biblioteketsystem
public class Loan
{
    public int Id { get; set; } //unikt Id för lånet
public int UserId { get; set;} //Id för användaren som lånar boken
public int BookId { get; set;} //Id för boken som lånas
public DateTime LoanDate { get; set; } //datumet då boken lånades
public DateTime? ReturnDate { get; set; } //datum då boken lämnades tillbaka (kan vara null)

}