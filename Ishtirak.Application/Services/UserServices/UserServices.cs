
using Ishtirak.Application.Models.DTOs.UserDtos;
using Ishtirak.Application.Models.InputModels.UserInputModels;
using Ishtirak.Domains.Entities;
using Ishtirak.Domains.Repositories;
using Microsoft.AspNetCore.Identity;

namespace Ishtirak.Application.Services.UserServices
{
    public class UserService : IUserService
    {
        private readonly IRepository<User> _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly ITokenGenerator _tokenGenerator;

        private readonly IRepository<Role> _roleRepository;



        public UserService(
            IRepository<User> userRepository,
            IRepository<Role> roleRepository,
            IPasswordHasher<User> passwordHasher,
            ITokenGenerator tokenGenerator)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _passwordHasher = passwordHasher;
            _tokenGenerator = tokenGenerator;
        }


        public async Task<UserRegisterDto> Register(
            UserRegisterInputModel model,
            CancellationToken cancellationToken)
        {
            var email = model.Email.Trim().ToLowerInvariant();

            var existingUser =
                await _userRepository.GetOneByFilter(
                    x => x.Email == email,
                    "",
                    cancellationToken);

            if (existingUser != null)
            {
                throw new InvalidOperationException(
                    "Email already exists.");
            }

            var employeeRole =
                await _roleRepository.GetOneByFilter(
                    x => x.Name == "Employee",
                    "",
                    cancellationToken);

            if (employeeRole == null)
            {
                throw new InvalidOperationException(
                    "Employee role is not configured.");
            }

            var user = new User
            {
                Name = model.Name.Trim(),
                Email = email
            };

            user.Password = _passwordHasher.HashPassword(
                user, model.Password);

            user.UserRoles.Add(new UserRole
            {
                User = user,
                RoleId = employeeRole.ID
            });

            await _userRepository.AddAsync(
                user, cancellationToken);

            await _userRepository.SaveChangesAsync(
                cancellationToken);

            return new UserRegisterDto
            {
                ID = user.ID,
                Name = user.Name,
                Email = user.Email,
                Role = employeeRole.Name
            };
        }


        public async Task<UserLoginDto?> Login(
            UserLoginInputModel userLoginInputModel,
            CancellationToken cancellationToken)
        {
            if (userLoginInputModel == null ||
                string.IsNullOrWhiteSpace(userLoginInputModel.Email) ||
                string.IsNullOrWhiteSpace(userLoginInputModel.Password))
            {
                return null;
            }

            string includes =
                $"{nameof(User.UserRoles)}.{nameof(UserRole.Role)}";

            var email = userLoginInputModel.Email
                .Trim()
                .ToLowerInvariant();

            var user = await _userRepository.GetOneByFilter(
                x => x.Email.ToLower() == email,
                includes,
                cancellationToken);

            if (user == null)
            {
                return null;
            }

            var passwordResult =
                _passwordHasher.VerifyHashedPassword(
                    user,
                    user.Password,
                    userLoginInputModel.Password);

            if (passwordResult ==
                PasswordVerificationResult.Failed)
            {
                return null;
            }

            var token = _tokenGenerator.GenerateToken(user);

            return new UserLoginDto
            {
                ID = user.ID,
                Name = user.Name,
                Email = user.Email,
                TokenData = token
            };
        }
    }
}
