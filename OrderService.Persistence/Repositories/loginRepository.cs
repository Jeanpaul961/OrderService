using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Dapper;
using OrderService.Domain.Entities;
using OrderService.Domain.Repositories;


namespace OrderService.Persistence.Repositories;

public class LoginRepository : ILoginRepository
{
    private readonly DapperContext _context;
    public LoginRepository(DapperContext context) => _context = context;

    public async Task<Login?> GetByUsernameAsync(string username)
    {
        using var conn = _context.CreateConnection();
        var sql = @"SELECT id, username, password_hash, role, created_by, created_date,
                           updated_by, updated_date, is_active, is_deleted
                    FROM ""order"".login
                    WHERE username = @Username AND is_deleted = FALSE AND is_active = TRUE;";
        return await conn.QueryFirstOrDefaultAsync<Login>(sql, new { Username = username });
    }
}
