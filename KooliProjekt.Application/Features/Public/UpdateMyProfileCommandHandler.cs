using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class UpdateMyProfileCommandHandler : IRequestHandler<UpdateMyProfileCommand, OperationResult<int?>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public UpdateMyProfileCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<int?>> Handle(UpdateMyProfileCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int?>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }

            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId.Value, cancellationToken);
            if (user == null)
            {
                return result;
            }

            var userNameTaken = await _dbContext.Users
                .AnyAsync(u => u.UserName == request.UserName && u.Id != user.Id, cancellationToken);
            if (userNameTaken)
            {
                return result.AddPropertyError("UserName", "User name '" + request.UserName + "' is already taken");
            }

            var emailTaken = await _dbContext.Users
                .AnyAsync(u => u.Email == request.Email && u.Id != user.Id, cancellationToken);
            if (emailTaken)
            {
                return result.AddPropertyError("Email", "Email '" + request.Email + "' is already in use");
            }

            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.Email = request.Email;
            user.UserName = request.UserName;

            await _dbContext.SaveChangesAsync(cancellationToken);

            result.Value = user.Id;

            return result;
        }
    }
}
