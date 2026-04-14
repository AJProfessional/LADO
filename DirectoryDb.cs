using Microsoft.EntityFrameworkCore;
using LADOapi.Models;

namespace LADOapi;

public class DirectoryDb : DbContext
{
    public DirectoryDb(DbContextOptions<DirectoryDb> options) 
        : base(options) {}

    public DbSet<DirectoryModel> Directories { get; set; }
    public DbSet<FileModel> Files { get; set; }
    // public DbSet<DirectoryEntry> DirectoryEntries { get; set; }

    // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    // {
    //     optionsBuilder.UseSqlite("Data Source=directory.db");
    // }
}