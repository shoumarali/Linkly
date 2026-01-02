using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Statistic> Statistics { get;  }
    DbSet<LinkTable> Links { get;  }

    DbSet<UserOtp> UsersOtp{ get;}
    
    DbSet<RefreshToken> RefreshTokens { get;  }
    
    DbSet<OtpRequestToken> OtpRequestTokens { get;  }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}