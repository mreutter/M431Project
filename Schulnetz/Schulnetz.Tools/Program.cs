using Microsoft.AspNetCore.Identity;
using SchulnetzAPI.DataAccess.Model;

var hasher = new PasswordHasher<UserAccount>();

var dummyUser = new UserAccount
{
    Email = "regula.tobler@zg.ch"
};

string password = "Test123!";
string hash = hasher.HashPassword(dummyUser, password);

Console.WriteLine(hash);
