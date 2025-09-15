using Entity.Concrete;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Concrete.Context
{
    public class DataContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder.UseSqlServer(@"Server=89.252.180.91\MSSQLSERVER2014;Database=Web3308DB;user id=erolcann_web3308;password=#9s5Rhd62;Trusted_Connection=true;Integrated Security=false");
            optionsBuilder.UseSqlServer(@"Server=ErolCanMateBook\SQLEXPRESS;Database=Sms-Okul-2;TrustServerCertificate=True;Trusted_Connection=true");
        }

        public DbSet<Administrator> Administrator { get; set; }
        public DbSet<Behaviour> Behaviour { get; set; }
        public DbSet<BehaviourType> BehaviourType { get; set; }
        public DbSet<ClassNumberBranch> ClassNumberBranch { get; set; }
        public DbSet<Institution> Institution { get; set; }
        public DbSet<Parent> Parent { get; set; }
        public DbSet<Student> Student { get; set; }
        public DbSet<StudentBehaviour> StudentBehaviour { get; set; }
        public DbSet<StudentUniformTracking> StudentUniformTracking { get; set; }
        public DbSet<Teacher> Teacher { get; set; }
        public DbSet<TeacherClassNumberBranch> TeacherClassNumberBranch { get; set; }
        public DbSet<TeacherType> TeacherType { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<UserLoginSmsPassword> UserLoginSmsPassword { get; set; }
        public DbSet<UserOperationClaim> UserOperationClaim { get; set; }
        public DbSet<OperationClaim> OperationClaim { get; set; }
        public DbSet<InstitutionInUser> InstitutionInUser { get; set; }
        public DbSet<City> City { get; set; }
        public DbSet<District> District { get; set; }

    }
}
