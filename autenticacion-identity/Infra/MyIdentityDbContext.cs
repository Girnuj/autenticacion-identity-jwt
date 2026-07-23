using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace autenticacion_identity.Infra;

public class MyIdentityDbContext(DbContextOptions<MyIdentityDbContext> options) 
    : IdentityDbContext<MyApplicationUser>(options)
{

}

public class MyApplicationUser : IdentityUser
{
    // Add any additional properties you want for your application user here
}
