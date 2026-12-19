using citipassBD.BLL.DTOs.Citizens;
using citipassBD.DAL.Enums;

namespace citipassBD.BLL.Services.Interfaces
{
    public interface ICitizenService
    {
        Task<CitizenResponseDto> CreateCitizenAsync(
            CreateCitizenDto dto,
            CancellationToken cancellationToken = default);

        Task<CitizenResponseDto?> GetCitizenByIdAsync(
            long citizenId,
            CancellationToken cancellationToken = default);

        Task<CitizenResponseDto?> GetCitizenByCitiPassNumberAsync(
            string citiPassNumber,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<CitizenResponseDto>> GetCitizensByPhoneNumberAsync(
            string phoneNumber,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<CitizenResponseDto>> GetAllCitizensAsync(
            CancellationToken cancellationToken = default);

        Task<CitizenResponseDto> UpdateCitizenAsync(
            long citizenId,
            UpdateCitizenDto dto,
            CancellationToken cancellationToken = default);

        Task<bool> UpdateCitizenStatusAsync(
            long citizenId,
            CitizenStatus status,
            CancellationToken cancellationToken = default);
    }
}
