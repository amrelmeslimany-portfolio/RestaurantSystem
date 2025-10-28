using RestaurantSystem.Email.API.Data;

namespace RestaurantSystem.Email.API.Repository
{
    public class WrapperRepository(DBMasterContext context) : IWrapperRepository
    {
        public IEmailRepository? _emails;

        public IEmailRepository Emails
        {
            get
            {
                _emails ??= new EmailRepository(context);
                return _emails;
            }
        }
    }
}