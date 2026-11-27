using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, OperationResult<int?>>
    {
        private readonly ApplicationDbContext _dbContext;

        public RegisterUserCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<int?>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int?>();

            var userNameTaken = await _dbContext.Users.AnyAsync(u => u.UserName == request.UserName, cancellationToken);
            if (userNameTaken)
            {
                return result.AddPropertyError("UserName", "User name '" + request.UserName + "' is already taken");
            }

            var emailTaken = await _dbContext.Users.AnyAsync(u => u.Email == request.Email, cancellationToken);
            if (emailTaken)
            {
                return result.AddPropertyError("Email", "Email '" + request.Email + "' is already in use");
            }

            var user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                UserName = request.UserName,
                PasswordHash = PasswordHelper.Hash(request.Password),
                IsAdmin = false
            };

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync(cancellationToken);

            result.Value = user.Id;

            return result;
        }
    }
}
