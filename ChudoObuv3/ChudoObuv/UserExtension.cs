namespace ChudoObuv
{
    public partial class User
    {
        public string FullName
        {
            get { return (LastName + " " + FirstName + " " + MiddleName).Trim(); }
        }
    }
}
