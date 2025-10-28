using RestaurantSystem.Email.API.DTO;
using RestaurantSystem.Email.API.Models;

namespace RestaurantSystem.Email.API.Repository
{
    public interface IEmailRepository
    {
        public Task<int> Create(CreateEmailDTO dto);

        public Task CreateMultiple(List<CreateEmailDTO> dto);

        public Task<List<GetEmailModel>> GetUnSentList();

        public Task<int> ChangeStatus(ChangeEmailStatusDTO dto);
    }
}