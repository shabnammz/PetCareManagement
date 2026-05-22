using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PetCareManagement.Application.DTOs;
using PetCareManagement.Application.DTOs.AuthDto;
using PetCareManagement.Application.Interfaces.Repositories.Generic;
using PetCareManagement.Application.Interfaces.Services;
using PetCareManagement.Domain.Entities;
using PetCareManagement.Domain.Entities.Enums;
using PetCareManagement.Domain.Exceptions;
using PetCareManagement.Persistence.Contexts;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PetCareManagement.Persistence.Implementations.Services
{
    internal class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly AppDbContext _context;
        private readonly IRepository<Customer> _customerRepo;
        private readonly IRepository<ServiceProvider> _serviceProviderRepo;
        private readonly IRepository<RegistrationCode> _registrationCodeRepo;
        private readonly IFileStorageService _fileStorageService;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IEmailService _emailService;


        public AuthService(IConfiguration configuration, IMapper mapper, IFileStorageService fileStorageService, IRepository<RegistrationCode> registrationCodeRepo, IRepository<ServiceProvider> serviceProviderRepo, IRepository<Customer> customerRepo, AppDbContext context, UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, IEmailService emailService)
        {
            _configuration = configuration;
            _mapper = mapper;
            _fileStorageService = fileStorageService;
            _registrationCodeRepo = registrationCodeRepo;
            _serviceProviderRepo = serviceProviderRepo;
            _customerRepo = customerRepo;
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
        }

        public async Task<TokenResponseDto> RegisterAdminAsync(RegisterAdminDto dto)
        {
            var adminExists = await _userManager.GetUsersInRoleAsync(Role.Admin.ToString());
            if (adminExists.Any())
                throw new Domain.Exceptions.InvalidOperationException("Admin already exists.");

            var existingEmail = await _userManager.FindByEmailAsync(dto.Email);
            if (existingEmail is not null)
                throw new Domain.Exceptions.InvalidOperationException("Email already in use.");

            var existingUsername = await _userManager.FindByNameAsync(dto.UserName);
            if (existingUsername is not null)
                throw new Domain.Exceptions.InvalidOperationException("Username already in use.");

            if (dto.Image == null)
                throw new Domain.Exceptions.InvalidOperationException("Image is null");
            var imageUrl = await _fileStorageService.FileCreateAsync(dto.Image);
            try
            {
                var user = _mapper.Map<AppUser>(dto);
                user.Image = imageUrl;

                var result = await _userManager.CreateAsync(user, dto.Password);
                if (!result.Succeeded)
                    throw new Domain.Exceptions.InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));

                await _userManager.AddToRoleAsync(user, Role.Admin.ToString());

                await _userManager.UpdateSecurityStampAsync(user);
                user.EmailConfirmed = true;
                await _userManager.UpdateAsync(user);

                var token = GenerateJwtToken(user, Role.Admin.ToString());

                return new TokenResponseDto
                {
                    UserName = user.UserName!,
                    Expires = DateTime.UtcNow.AddHours(24)
                };
            }
            catch
            {
                if (imageUrl is not null)
                    await _fileStorageService.FileDeleteAsync(imageUrl);
                throw;
            }


        }

        public async Task<TokenResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user == null) throw new Domain.Exceptions.InvalidOperationException("User is unauthorize");
            var isPasswordValid = await _userManager.CheckPasswordAsync(user, dto.Password);

            if (!isPasswordValid)
                throw new Domain.Exceptions.InvalidOperationException("Email or password incorrect.");

            if (!await _userManager.IsEmailConfirmedAsync(user))
                throw new Domain.Exceptions.InvalidOperationException("Please confirm your email before logging in.");

            var userRoles = await _userManager.GetRolesAsync(user);

            var token = GenerateJwtToken(user, userRoles.FirstOrDefault());

            return new TokenResponseDto
            {
                Token = token,
                UserName = user.UserName!,
                Expires = DateTime.UtcNow.AddHours(24)
            };
        }

        public async Task RegisterCustomerAsync(RegisterCustomerDto dto)
        {
            var existingEmail = await _userManager.FindByEmailAsync(dto.Email);
            if (existingEmail is not null)
                throw new Domain.Exceptions.InvalidOperationException("Email already in use.");

            var existingUsername = await _userManager.FindByNameAsync(dto.UserName);
            if (existingUsername is not null)
                throw new Domain.Exceptions.InvalidOperationException("Username already in use.");

            string? imageUrl = null;
            if (dto.Image == null)
                throw new Domain.Exceptions.InvalidOperationException("Image is null");

            imageUrl = await _fileStorageService.FileCreateAsync(dto.Image);

            try
            {
                var user = _mapper.Map<AppUser>(dto);
                user.Image = imageUrl;
                user.Customer = new Customer();

                var result = await _userManager.CreateAsync(user, dto.Password);
                if (!result.Succeeded)
                    throw new Domain.Exceptions.InvalidOperationException(
                        string.Join(", ", result.Errors.Select(e => e.Description)));

                await _userManager.AddToRoleAsync(user, Role.Customer.ToString());

                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

                await _emailService.SendAsync(
                    to: user.Email!,
                    subject: "Confirm Your Email",
                    body: $"Your email confirmation token: {encodedToken}"
                );
            }
            catch
            {
                if (imageUrl is not null)
                    await _fileStorageService.FileDeleteAsync(imageUrl);
                throw;
            }
        }

        public async Task ConfirmEmailAsync(ConfirmEmailDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user is null)
                throw new Domain.Exceptions.InvalidOperationException("No account found with this email address.");

            var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(dto.Token));

            var result = await _userManager.ConfirmEmailAsync(user, decodedToken);
            if (!result.Succeeded)
                throw new Domain.Exceptions.InvalidOperationException(result.Errors.First().Description);
        }



        //public async Task RegisterServiceProviderAsync(RegisterServiceProviderDto dto)
        //{
        //    var existingEmail = await _userManager.FindByEmailAsync(dto.Email);
        //    if (existingEmail is not null)
        //        throw new Domain.Exceptions.InvalidOperationException("Email already in use.");

        //    var existingUsername = await _userManager.FindByNameAsync(dto.UserName);
        //    if (existingUsername is not null)
        //        throw new Domain.Exceptions.InvalidOperationException("Username already in use.");

        //    var registrationCode = await _registrationCodeRepo
        //        .GetAll(rc => rc.Code == dto.RegistrationCode)
        //        .FirstOrDefaultAsync();

        //    if (registrationCode is null)
        //        throw new Domain.Exceptions.InvalidOperationException("Invalid registration code.");

        //    if (registrationCode.IsUsed)
        //        throw new Domain.Exceptions.InvalidOperationException("Registration code already used.");

        //    string? imageUrl = null;
        //    if (dto.Image != null)
        //        imageUrl = await _fileStorageService.FileCreateAsync(dto.Image);

        //    try
        //    {
        //        var user = _mapper.Map<AppUser>(dto);
        //        user.Image = imageUrl;
        //        user.ServiceProvider = new ServiceProvider
        //        {
        //            RegistrationCodeUsed = dto.RegistrationCode,
        //            ExperienceYears = dto.ExperienceYears,
        //            ProviderType = dto.ProviderType,
        //            Info = dto.Info,
        //        };

        //        var result = await _userManager.CreateAsync(user, dto.Password);
        //        if (!result.Succeeded)
        //            throw new Domain.Exceptions.InvalidOperationException(
        //                string.Join(", ", result.Errors.Select(e => e.Description)));

        //        registrationCode.IsUsed = true;
        //        registrationCode.UsedAt = DateTime.UtcNow;
        //        _registrationCodeRepo.Update(registrationCode);
        //        await _registrationCodeRepo.SaveChangesAsync();

        //        await _userManager.AddToRoleAsync(user, Role.ServiceProvider.ToString());

        //        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        //        var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

        //        await _emailService.SendAsync(
        //            to: user.Email!,
        //            subject: "Confirm Your Email",
        //            body: $"Your email confirmation token: {encodedToken}"
        //        );
        //    }
        //    catch
        //    {
        //        if (imageUrl is not null)
        //            await _fileStorageService.FileDeleteAsync(imageUrl);
        //        throw;
        //    }
        //}
        public async Task RegisterServiceProviderAsync(RegisterServiceProviderDto dto)
        {
            try
            {
                var existingEmail = await _userManager.FindByEmailAsync(dto.Email);
                if (existingEmail is not null)
                    throw new AlreadyExistsException("Email already in use.");

                var existingUsername = await _userManager.FindByNameAsync(dto.UserName);
                if (existingUsername is not null)
                    throw new AlreadyExistsException("Username already in use.");

                var registrationCode = await _registrationCodeRepo
                    .GetAll(rc => rc.Code == dto.RegistrationCode)
                    .FirstOrDefaultAsync();

                if (registrationCode is null)
                    throw new AlreadyExistsException("Invalid registration code.");

                if (registrationCode.IsUsed)
                    throw new AlreadyExistsException("Registration code already used.");

                string? imageUrl = null;
                if (dto.Image == null)
                    throw new Domain.Exceptions.InvalidOperationException("Image is null");

                imageUrl = await _fileStorageService.FileCreateAsync(dto.Image);

                var user = _mapper.Map<AppUser>(dto);
                user.Image = imageUrl;
                user.ServiceProvider = new ServiceProvider
                {
                    RegistrationCodeUsed = dto.RegistrationCode,
                    ExperienceYears = dto.ExperienceYears,
                    ProviderType = dto.ProviderType,
                    Info = dto.Info,
                };

                var result = await _userManager.CreateAsync(user, dto.Password);
                if (!result.Succeeded)
                    throw new Domain.Exceptions.InvalidOperationException(
                        string.Join(", ", result.Errors.Select(e => e.Description)));

                registrationCode.IsUsed = true;
                registrationCode.UsedAt = DateTime.UtcNow;
                _registrationCodeRepo.Update(registrationCode);
                await _registrationCodeRepo.SaveChangesAsync();

                await _userManager.AddToRoleAsync(user, Role.ServiceProvider.ToString());

                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

                await _emailService.SendAsync(
                    to: user.Email!,
                    subject: "Confirm Your Email",
                    body: $"Your email confirmation token: {encodedToken}"
                );
            }
            catch (Exception ex)
            {
                // Terminal-da görəcəksən
                Console.WriteLine("=== EXCEPTION ===");
                Console.WriteLine($"Type: {ex.GetType().FullName}");
                Console.WriteLine($"Message: {ex.Message}");
                Console.WriteLine($"Inner: {ex.InnerException?.Message}");
                Console.WriteLine($"Inner2: {ex.InnerException?.InnerException?.Message}");
                Console.WriteLine($"Stack: {ex.StackTrace}");
                throw;
            }
        }

        public async Task ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user is null)
                throw new Domain.Exceptions.InvalidOperationException("No account found with this email address.");

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            await _emailService.SendAsync(
                to: user.Email,
                subject: "Reset Your Password",
                body: $"Use the following token to reset your password: {encodedToken}"
            );
        }

        public async Task ResetPasswordAsync(ResetPasswordDto dto)
        {
            if (dto.NewPassword != dto.ConfirmPassword)
                throw new Domain.Exceptions.InvalidOperationException("Passwords do not match.");

            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user is null)
                throw new Domain.Exceptions.InvalidOperationException("No account found with this email address.");

            var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(dto.Token));

            var result = await _userManager.ResetPasswordAsync(user, decodedToken, dto.NewPassword);
            if (!result.Succeeded)
                throw new Domain.Exceptions.InvalidOperationException(result.Errors.First().Description);
        }

        //public async Task<TokenResponseDto> RegisterServiceProviderAsync(RegisterServiceProviderDto dto)
        //{
        //    var existingEmail = await _userManager.FindByEmailAsync(dto.Email);
        //    if (existingEmail is not null)
        //        throw new Domain.Exceptions.InvalidOperationException("Email already in use.");

        //    var existingUsername = await _userManager.FindByNameAsync(dto.UserName);
        //    if (existingUsername is not null)
        //        throw new Domain.Exceptions.InvalidOperationException("Username already in use.");

        //    var registrationCode = await _registrationCodeRepo
        //        .GetAll(x => x.Code == dto.RegistrationCode)
        //        .FirstOrDefaultAsync();

        //    if (registrationCode is null)
        //        throw new Domain.Exceptions.InvalidOperationException("Invalid registration code.");

        //    if (registrationCode.IsUsed)
        //        throw new Domain.Exceptions.InvalidOperationException("Registration code already used.");

        //    string? imageUrl = null;
        //    if (dto.Image is not null)
        //    {
        //        imageUrl = await _fileStorageService.FileCreateAsync(dto.Image);
        //    }

        //    using var transaction = await _context.Database.BeginTransactionAsync();
        //    try
        //    {
        //        var user = _mapper.Map<AppUser>(dto);
        //        user.Image = imageUrl;

        //        var result = await _userManager.CreateAsync(user, dto.Password);
        //        if (!result.Succeeded)
        //            throw new Domain.Exceptions.InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));

        //        await _userManager.AddToRoleAsync(user, Role.ServiceProvider.ToString());
        //        var serviceProvider = _mapper.Map<ServiceProvider>(dto);
        //        serviceProvider.AppUserId = user.Id;
        //        _serviceProviderRepo.Add(serviceProvider);
        //        await _serviceProviderRepo.SaveChangesAsync();
        //        registrationCode.IsUsed = true;
        //        registrationCode.UsedByServiceProviderId = serviceProvider.Id;
        //        registrationCode.UsedAt = DateTime.UtcNow;
        //        _registrationCodeRepo.Update(registrationCode);
        //        await _registrationCodeRepo.SaveChangesAsync();
        //        await transaction.CommitAsync();
        //        var token = GenerateJwtToken(user, Role.ServiceProvider.ToString());

        //        return new TokenResponseDto
        //        {
        //            Token = token,
        //            UserName = user.UserName!,
        //            Expires = DateTime.UtcNow.AddHours(24)
        //        };
        //    }
        //    catch
        //    {
        //        await transaction.RollbackAsync();
        //        if (imageUrl is not null)
        //            await _fileStorageService.FileDeleteAsync(imageUrl);
        //        throw;
        //    }

        //}

        private string GenerateJwtToken(AppUser user, string role)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]!);

            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, user.Email!),
            new Claim(ClaimTypes.Name, $"{user.Name} {user.Surname}"),
            new Claim(ClaimTypes.Role, role),
            new Claim("username", user.UserName!)
        };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims, "Jwt", ClaimTypes.Name, ClaimTypes.Role),
                Expires = DateTime.UtcNow.AddHours(24),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }


        //private string GenerateJwtToken(AppUser user, string role)
        //{
        //    var tokenHandler = new JwtSecurityTokenHandler();
        //    var key = Encoding.ASCII.GetBytes(_configuration["Jwt:SecretKey"]!);

        //    var claims = new[]
        //    {
        //    new Claim(ClaimTypes.NameIdentifier, user.Id),
        //    new Claim(ClaimTypes.Email, user.Email!),
        //    new Claim(ClaimTypes.Name, $"{user.Name} {user.Surname}"),
        //    new Claim(ClaimTypes.Role, role),
        //    new Claim("username", user.UserName!) 
        //};

        //    var tokenDescriptor = new SecurityTokenDescriptor
        //    {
        //        Subject = new ClaimsIdentity(claims),
        //        Expires = DateTime.UtcNow.AddHours(24),
        //        SigningCredentials = new SigningCredentials(
        //            new SymmetricSecurityKey(key),
        //            SecurityAlgorithms.HmacSha256Signature)
        //    };

        //    var token = tokenHandler.CreateToken(tokenDescriptor);
        //    return tokenHandler.WriteToken(token);
        //}


        public async Task<string> LogoutAsync()
        {
            await _signInManager.SignOutAsync();

            return "Successfully logged out";
        }

    }

}
