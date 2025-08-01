using Microsoft.EntityFrameworkCore;
using System.Data;
using Unisystem.Avaliacao.Domain.Entities.User;

namespace Unisystem.Avaliacao.PostgreSql;

public class PostgreSqlContext : DbContext
{
    #region attributes

    private readonly IDbConnection _dbConnection;

    #endregion

    #region constructors

    /// <summary>
    /// DefaultContext constructor
    /// </summary>
    /// <param name="options">db context options for database setup</param>
    public PostgreSqlContext(DbContextOptions<PostgreSqlContext> options) : base(options)
    {
        _dbConnection = base.Database.GetDbConnection();
    }

    #endregion

    #region methods

    /// <summary>
    /// configs the database creationg
    /// </summary>
    /// <param name="builder">model collection for building de model by code first</param>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<UserEntity>(a =>
        {
            a.ToTable("Users");
            a.HasKey(a => a.Id);
        });

    }

    #endregion

    #region tables

    public DbSet<UserEntity> Users { get; set; }

    #endregion

    #region properties

    public IDbConnection DbConnection => _dbConnection;

    #endregion
}
