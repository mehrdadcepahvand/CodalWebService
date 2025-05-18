using Microsoft.Owin.Security.OAuth;
using System.Security.Claims;
using System.Threading.Tasks;
using LoanScoringWebService;

namespace LoanScoringWebService
{
    public class MyAuthorizationServerProvider : OAuthAuthorizationServerProvider
    {
        public override async Task ValidateClientAuthentication(OAuthValidateClientAuthenticationContext context)
        {
            context.Validated();
        }
        public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
        {
            //using (UserRepository _repo = new UserRepository())
            {
                //var user = _repo.ValidateUser(context.UserName, context.Password);
                //var user = _repo.ValidateUser(context.UserName);
                //if (user == null)
                //{
                //    context.SetError("invalid_grant", "نام کاربری یا گذر واژه نادرست است.");
                //    return;
                //}
                var identity = new ClaimsIdentity(context.Options.AuthenticationType);
                //identity.AddClaim(new Claim(ClaimTypes.Role, user.UserGroup.Name));
                identity.AddClaim(new Claim(ClaimTypes.Role, "Admin"));
                //identity.AddClaim(new Claim(ClaimTypes.Name, user.UserID));
                identity.AddClaim(new Claim(ClaimTypes.Name, "m.sepahvand"));                
                context.Validated(identity);
            }
        }
    }
}