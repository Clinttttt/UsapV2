using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Usap.Shared.Entity;
using UsapV2.Domain.Entity;

namespace Usap.Shared.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<AnonymousUser> users { get; set; }
        public DbSet<ChatMessage> chat_messages { get; set; }
        public DbSet<MatchSession> match_sessions { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<MatchSession>()
                  .HasMany(s => s.chat_list)
                  .WithOne(s => s.match_info)
                  .HasForeignKey(s => s.match_id)
                  .HasPrincipalKey(s => s.match_id)
                  .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<MatchSession>()
                  .HasOne(s=> s.avatar)
                  .WithMany(s=> s.match_sessions)
                  .HasForeignKey(s=> s.avatar_id)
                  .OnDelete(deleteBehavior: DeleteBehavior.Restrict);



            builder.Entity<Avatar>().HasData(
       new Avatar { Id = 1, name = "Mystery Fox", avatar = "🦊", gradient_start = "#f97316", gradient_end = "#ec4899" },
       new Avatar { Id = 2, name = "Silent Star", avatar = "⭐", gradient_start = "#8b5cf6", gradient_end = "#6366f1" },
       new Avatar { Id = 3, name = "Brave Cat", avatar = "🐱", gradient_start = "#ec4899", gradient_end = "#f43f5e" },
       new Avatar { Id = 4, name = "Shadow Wolf", avatar = "🐺", gradient_start = "#06b6d4", gradient_end = "#3b82f6" },
       new Avatar { Id = 5, name = "Gentle Panda", avatar = "🐼", gradient_start = "#10b981", gradient_end = "#14b8a6" },
       new Avatar { Id = 6, name = "Wild Hawk", avatar = "🦅", gradient_start = "#f59e0b", gradient_end = "#f97316" },
       new Avatar { Id = 7, name = "Chill Bear", avatar = "🐻", gradient_start = "#a855f7", gradient_end = "#ec4899" },
       new Avatar { Id = 8, name = "Quick Bunny", avatar = "🐰", gradient_start = "#f43f5e", gradient_end = "#f97316" },
       new Avatar { Id = 9, name = "Frost Penguin", avatar = "🐧", gradient_start = "#38bdf8", gradient_end = "#06b6d4" },
       new Avatar { Id = 10, name = "Ember Dragon", avatar = "🐉", gradient_start = "#ef4444", gradient_end = "#f97316" }
            );
        }

    }


}
