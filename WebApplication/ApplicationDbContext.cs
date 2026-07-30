using Microsoft.EntityFrameworkCore;
using WebApplication.Models;

namespace WebApplication.Data
{
    public class ApplicationDbContext : DbContext
    {
        //마이그레이션 (명령어) -> 내 데이터 클래스 모양 그대로 DB 테이블을 알아서 만들어줘
        public DbSet<GameResult> GameResult { get; set; }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {

        }
    }
}
