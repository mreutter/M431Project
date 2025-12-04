using SchulnetzAPI.DataAccess.Model;

namespace SchulnetzAPI.DataAccess.Repository;

public interface IAuthRepository
{
    //Comment
    Person? GetPersonByUsername(string username);
}
