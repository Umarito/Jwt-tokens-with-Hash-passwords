public class User : BaseEntity
{
    public string FullName{get;set;}=null!;
    public string Phone{get;set;}=null!;
    public string Email{get;set;}=null!;
    public UserRoles Role{get;set;}
    public string PasswordHash{get;set;}=null!;
    public List<Order> OrdersAsWaiter{get;set;}=new();
}