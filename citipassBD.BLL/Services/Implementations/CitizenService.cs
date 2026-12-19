using System.Net.Mail;
using citipassBD.BLL.DTOs.Citizens;
using citipassBD.BLL.Services.Interfaces;
using citipassBD.DAL.Entities;
using citipassBD.DAL.Enums;
using citipassBD.DAL.Repositories.Interfaces;

namespace citipassBD.BLL.Services.Implementations
{
    public class CitizenService : ICitizenService
    {
        private readonly ICitizenRepository _repository;

        public CitizenService(ICitizenRepository repository)
        {
            _repository = repository;
        }

        public async Task<CitizenResponseDto> CreateCitizenAsync(
            CreateCitizenDto dto,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var citiPassNumber = ValidateRequiredText(
                dto.CitiPassNumber,
                50,
                "CitiPass number");
            var fullName = ValidateRequiredText(
                dto.FullName,
                200,
                "Full name");
            var phoneNumber = ValidatePhoneNumber(dto.PhoneNumber);
            var email = NormalizeEmail(dto.Email);
            ValidateDateOfBirth(dto.DateOfBirth);
            ValidateGender(dto.Gender);

            if (await _repository.AnyAsync(
                citizen => citizen.CitiPassNumber == citiPassNumber,
                cancellationToken))
            {
                throw new InvalidOperationException(
                    "A citizen with this CitiPass number already exists.");
            }

            var now = DateTime.UtcNow;
            var citizen = new Citizen
            {
                CitiPassNumber = citiPassNumber,
                FullName = fullName,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                PhoneNumber = phoneNumber,
                Email = email,
                PresentAddress = NormalizeOptionalText(dto.PresentAddress, 500, "Present address"),
                PermanentAddress = NormalizeOptionalText(dto.PermanentAddress, 500, "Permanent address"),
                ProfilePhotoUrl = NormalizeOptionalText(dto.ProfilePhotoUrl, 1000, "Profile photo URL"),
                Status = CitizenStatus.PendingVerification,
                IsPhoneVerified = false,
                RegisteredAt = now,
                CreatedAt = now
            };

            await _repository.AddAsync(citizen, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return MapToResponse(citizen);
        }

        public async Task<CitizenResponseDto?> GetCitizenByIdAsync(
            long citizenId,
            CancellationToken cancellationToken = default)
        {
            ValidateCitizenId(citizenId);
            var citizen = await _repository.GetByIdAsync(citizenId, cancellationToken);
            return citizen is null ? null : MapToResponse(citizen);
        }

        public async Task<CitizenResponseDto?> GetCitizenByCitiPassNumberAsync(
            string citiPassNumber,
            CancellationToken cancellationToken = default)
        {
            citiPassNumber = ValidateRequiredText(
                citiPassNumber,
                50,
                "CitiPass number");
            var citizen = await _repository.GetByCitiPassNumberAsync(
                citiPassNumber,
                cancellationToken);
            return citizen is null ? null : MapToResponse(citizen);
        }

        public async Task<IReadOnlyList<CitizenResponseDto>> GetCitizensByPhoneNumberAsync(
            string phoneNumber,
            CancellationToken cancellationToken = default)
        {
            phoneNumber = ValidatePhoneNumber(phoneNumber);
            var citizens = await _repository.GetByPhoneNumberAsync(
                phoneNumber,
                cancellationToken);
            return citizens.Select(MapToResponse).ToList();
        }

        public async Task<IReadOnlyList<CitizenResponseDto>> GetAllCitizensAsync(
            CancellationToken cancellationToken = default)
        {
            var citizens = await _repository.GetAllAsync(cancellationToken);
            return citizens.Select(MapToResponse).ToList();
        }

        public async Task<CitizenResponseDto> UpdateCitizenAsync(
            long citizenId,
            UpdateCitizenDto dto,
            CancellationToken cancellationToken = default)
        {
            ValidateCitizenId(citizenId);
            ArgumentNullException.ThrowIfNull(dto);

            var fullName = ValidateRequiredText(dto.FullName, 200, "Full name");
            var phoneNumber = ValidatePhoneNumber(dto.PhoneNumber);
            var email = NormalizeEmail(dto.Email);
            ValidateDateOfBirth(dto.DateOfBirth);
            ValidateGender(dto.Gender);

            var citizen = await _repository.GetByIdAsync(citizenId, cancellationToken)
                ?? throw new KeyNotFoundException("Citizen not found.");

            var phoneNumberChanged = !string.Equals(
                citizen.PhoneNumber,
                phoneNumber,
                StringComparison.Ordinal);

            citizen.FullName = fullName;
            citizen.DateOfBirth = dto.DateOfBirth;
            citizen.Gender = dto.Gender;
            citizen.PhoneNumber = phoneNumber;
            citizen.Email = email;
            citizen.PresentAddress = NormalizeOptionalText(dto.PresentAddress, 500, "Present address");
            citizen.PermanentAddress = NormalizeOptionalText(dto.PermanentAddress, 500, "Permanent address");
            citizen.ProfilePhotoUrl = NormalizeOptionalText(dto.ProfilePhotoUrl, 1000, "Profile photo URL");
            citizen.UpdatedAt = DateTime.UtcNow;

            if (phoneNumberChanged)
            {
                citizen.IsPhoneVerified = false;
                citizen.Status = CitizenStatus.PendingVerification;
            }

            _repository.Update(citizen);
            await _repository.SaveChangesAsync(cancellationToken);

            return MapToResponse(citizen);
        }

        public async Task<bool> UpdateCitizenStatusAsync(
            long citizenId,
            CitizenStatus status,
            CancellationToken cancellationToken = default)
        {
            ValidateCitizenId(citizenId);

            if (!Enum.IsDefined(status))
            {
                throw new ArgumentException("Invalid citizen status.", nameof(status));
            }

            var citizen = await _repository.GetByIdAsync(citizenId, cancellationToken);
            if (citizen is null)
            {
                return false;
            }

            citizen.Status = status;
            citizen.UpdatedAt = DateTime.UtcNow;
            _repository.Update(citizen);
            await _repository.SaveChangesAsync(cancellationToken);
            return true;
        }

        private static CitizenResponseDto MapToResponse(Citizen citizen)
        {
            return new CitizenResponseDto
            {
                Id = citizen.Id,
                CitiPassNumber = citizen.CitiPassNumber,
                FullName = citizen.FullName,
                DateOfBirth = citizen.DateOfBirth,
                Gender = citizen.Gender?.ToString(),
                PhoneNumber = citizen.PhoneNumber,
                Email = citizen.Email,
                PresentAddress = citizen.PresentAddress,
                PermanentAddress = citizen.PermanentAddress,
                ProfilePhotoUrl = citizen.ProfilePhotoUrl,
                Status = citizen.Status.ToString(),
                IsPhoneVerified = citizen.IsPhoneVerified,
                RegisteredAt = citizen.RegisteredAt,
                CreatedAt = citizen.CreatedAt,
                UpdatedAt = citizen.UpdatedAt
            };
        }

        private static string ValidateRequiredText(
            string? value,
            int maximumLength,
            string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException($"{fieldName} is required.", fieldName);
            }

            var normalizedValue = value.Trim();
            if (normalizedValue.Length > maximumLength)
            {
                throw new ArgumentException(
                    $"{fieldName} cannot exceed {maximumLength} characters.",
                    fieldName);
            }

            return normalizedValue;
        }

        private static string ValidatePhoneNumber(string? phoneNumber)
        {
            return ValidateRequiredText(phoneNumber, 20, "Phone number");
        }

        private static string? NormalizeEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            email = email.Trim().ToLowerInvariant();
            if (email.Length > 254)
            {
                throw new ArgumentException("Email cannot exceed 254 characters.", nameof(email));
            }

            try
            {
                var parsedAddress = new MailAddress(email);
                if (!string.Equals(parsedAddress.Address, email, StringComparison.Ordinal) ||
                    !email.Contains('.', StringComparison.Ordinal))
                {
                    throw new ArgumentException("Invalid email address.", nameof(email));
                }
            }
            catch (FormatException)
            {
                throw new ArgumentException("Invalid email address.", nameof(email));
            }

            return email;
        }

        private static string? NormalizeOptionalText(
            string? value,
            int maximumLength,
            string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            value = value.Trim();
            if (value.Length > maximumLength)
            {
                throw new ArgumentException(
                    $"{fieldName} cannot exceed {maximumLength} characters.",
                    fieldName);
            }

            return value;
        }

        private static void ValidateDateOfBirth(DateOnly? dateOfBirth)
        {
            if (dateOfBirth > DateOnly.FromDateTime(DateTime.UtcNow))
            {
                throw new ArgumentException("Date of birth cannot be in the future.", nameof(dateOfBirth));
            }
        }

        private static void ValidateGender(Gender? gender)
        {
            if (gender.HasValue && !Enum.IsDefined(gender.Value))
            {
                throw new ArgumentException("Invalid gender.", nameof(gender));
            }
        }

        private static void ValidateCitizenId(long citizenId)
        {
            if (citizenId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(citizenId), "Citizen ID must be positive.");
            }
        }
    }
}
