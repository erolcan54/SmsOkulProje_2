using Autofac;
using Business.Abstract.Services;
using Business.Concrete.Managers;
using Core.Utilities.Security.JWT;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.DependencyResolvers.Autofac
{
    public class AutofacBusinessModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<AuthManager>().As<IAuthService>().SingleInstance();
            builder.RegisterType<JwtHelper>().As<ITokenHelper>().SingleInstance();

            builder.RegisterType<AdminstratorManager>().As<IAdministratorService>().SingleInstance();
            builder.RegisterType<EfAdministratorDal>().As<IAdministratorDal>().SingleInstance();

            builder.RegisterType<BehaviourManager>().As<IBehaviourService>().SingleInstance();
            builder.RegisterType<EfBehaviourDal>().As<IBehaviourDal>().SingleInstance();

            builder.RegisterType<BehaviourTypeManager>().As<IBehaviourTypeService>().SingleInstance();
            builder.RegisterType<EfBehaviourTypeDal>().As<IBehaviourTypeDal>().SingleInstance();

            builder.RegisterType<ClassNumberBranchManager>().As<IClassNumberBranchService>().SingleInstance();
            builder.RegisterType<EfClassNumberBranchDal>().As<IClassNumberBranchDal>().SingleInstance();

            builder.RegisterType<InstitutionManager>().As<IInstitutionService>().SingleInstance();
            builder.RegisterType<EfInstitutionDal>().As<IInstitutionDal>().SingleInstance();

            builder.RegisterType<ParentManager>().As<IParentService>().SingleInstance();
            builder.RegisterType<EfParentDal>().As<IParentDal>().SingleInstance();

            builder.RegisterType<StudentBehaviourManager>().As<IStudentBehaviourService>().SingleInstance();
            builder.RegisterType<EfStudentBehaviourDal>().As<IStudentBehaviourDal>().SingleInstance();

            builder.RegisterType<StudentManager>().As<IStudentService>().SingleInstance();
            builder.RegisterType<EfStudentDal>().As<IStudentDal>().SingleInstance();

            builder.RegisterType<StudentUniformTrackingManager>().As<IStudentUniformTrackingService>().SingleInstance();
            builder.RegisterType<EfStudentUniformTrackingDal>().As<IStudentUniformTrackingDal>().SingleInstance();

            builder.RegisterType<TeacherClassNumberBranchManager>().As<ITeacherClassNumberBranchService>().SingleInstance();
            builder.RegisterType<EfTeacherClassNumberBranchDal>().As<ITeacherClassNumberBranchDal>().SingleInstance();

            builder.RegisterType<TeacherManager>().As<ITeacherService>().SingleInstance();
            builder.RegisterType<EfTeacherDal>().As<ITeacherDal>().SingleInstance();

            builder.RegisterType<TeacherTypeManager>().As<ITeacherTypeService>().SingleInstance();
            builder.RegisterType<EfTeacherTypeDal>().As<ITeacherTypeDal>().SingleInstance();

            builder.RegisterType<UserLoginSmsPasswordManager>().As<IUserLoginSmsPasswordService>().SingleInstance();
            builder.RegisterType<EfUserLoginSmsPasswordDal>().As<IUserLoginSmsPasswordDal>().SingleInstance();

            builder.RegisterType<UserManager>().As<IUserService>().SingleInstance();
            builder.RegisterType<EfUserDal>().As<IUserDal>().SingleInstance();

            builder.RegisterType<InstitutionInUserManager>().As<IinstitutionInUserService>().SingleInstance();
            builder.RegisterType<EfInstitutionInUserDal>().As<IinstitutionInUserDal>().SingleInstance();

            builder.RegisterType<UserOperationClaimManager>().As<IUserOperationClaimService>().SingleInstance();
            builder.RegisterType<EfUserOperationClaimDal>().As<IUserOperationClaimDal>().SingleInstance();

            builder.RegisterType<OperationClaimManager>().As<IOperationClaimService>().SingleInstance();
            builder.RegisterType<EfOperationClaimDal>().As<IOperationClaimDal>().SingleInstance();
        }
    }
}
