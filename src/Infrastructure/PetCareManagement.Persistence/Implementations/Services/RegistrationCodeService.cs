using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PetCareManagement.Application.DTOs.RegistrationCodes;
using PetCareManagement.Application.Interfaces.Repositories;
using PetCareManagement.Application.Interfaces.Repositories.Generic;
using PetCareManagement.Application.Interfaces.Services;
using PetCareManagement.Domain.Entities;
using PetCareManagement.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Persistence.Implementations.Services
{
    public class RegistrationCodeService : IRegistrationCodeService
    {
        private readonly IRegistrationCodeRepository _registrationCodeRepo;
        private readonly IMapper _mapper;

        public RegistrationCodeService(IMapper mapper, IRegistrationCodeRepository registrationCodeRepo)
        {
            _mapper = mapper;
            _registrationCodeRepo = registrationCodeRepo;
        }

        public async Task<RegistrationCodeListDto> CreateAsync(PostRegistrationCodeDto dto)
        {
            var exist = await _registrationCodeRepo.AnyAsync(r => r.Code == dto.Code);
            if (exist)
                throw new AlreadyExistsException("Code already exists."); 

            var code = _mapper.Map<RegistrationCode>(dto);
            code.CreatedAt = DateTime.UtcNow; 
            _registrationCodeRepo.Add(code);
            await _registrationCodeRepo.SaveChangesAsync(); 
            return _mapper.Map<RegistrationCodeListDto>(code);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var code = await _registrationCodeRepo.GetByIdAsync(id);
            if (code is null)
                throw new NotFoundException("Code not found.");
            if (code.IsUsed)
                throw new ConflictException("Cannot delete used code.");

            _registrationCodeRepo.Delete(code);
            await _registrationCodeRepo.SaveChangesAsync();
            return true;
        }
        public async Task<IEnumerable<RegistrationCodeListDto>> GetAllAsync(bool? isUsed = null, int page = 0, int take = 0)
        {
            var codes = await _registrationCodeRepo
                .GetAll(
                    filter: isUsed.HasValue ? x => x.IsUsed == isUsed.Value : null,
                    sort: x => x.CreatedAt,
                    isDescending: true,
                    page: page,
                    take: take,
                    includes: new[] { "ServiceProvider", "ServiceProvider.AppUser" }
                ).ToListAsync();

            return _mapper.Map<IEnumerable<RegistrationCodeListDto>>(codes);
        }

        public async Task<RegistrationCodeListDto> GetByIdAsync(long id)
        {
            var code = await _registrationCodeRepo.GetByIdAsync(
                id,
                includes: new[] { "ServiceProvider", "ServiceProvider.AppUser" }
                );
            if (code is null)
                throw new NotFoundException("Code not found.");

            return _mapper.Map<RegistrationCodeListDto>(code);
        }

        public async Task<int> GetTotalCountAsync(bool? isUsed = null)
        {
            return await _registrationCodeRepo
                .GetAll(
                    filter: isUsed.HasValue ? x => x.IsUsed == isUsed.Value : null
                )
                .CountAsync();
        }
    }
}
