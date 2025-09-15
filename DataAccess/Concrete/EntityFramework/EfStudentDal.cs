using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using DataAccess.Concrete.Context;
using Entity.Concrete;
using Entity.Dto.StudentDtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfStudentDal : EfBaseRepository<Student, DataContext>, IStudentDal
    {
        public async Task<List<DisplayStudentDto>> GetListClassNumberBranchId(int classNumberBranchId)
        {
            using (var context = new DataContext()) 
            {
                var result = from student in context.Student
                             join classNumberBranch in context.ClassNumberBranch
                             on student.ClassNumberBranchId equals classNumberBranch.Id
                             join institution in context.Institution
                             on student.InstitutionId equals institution.Id
                             where student.ClassNumberBranchId == classNumberBranchId
                             select new DisplayStudentDto
                             {
                                 ClassBranch=classNumberBranch.ClassBranch,
                                 ClassName=classNumberBranch.ClassName,
                                 ClassNumberBranchId=student.ClassNumberBranchId,
                                 CreatedDate=student.CreatedDate,
                                 DeletedDate=student.DeletedDate,
                                 Id=student.Id,
                                 InstitutionId=student.InstitutionId,
                                 InstitutionName=institution.InstitutionName,
                                 Name=student.Name,
                                 StudentNumber=student.StudentNumber,
                                 SurName=student.SurName,
                                 UpdatedDate=student.UpdatedDate                               
                             };
                return await result.ToListAsync();
            }
        }

        public async Task<List<DisplayStudentDto>> GetListInstitutionId(int institutionId)
        {
            using (var context = new DataContext())
            {
                var result = from student in context.Student
                             join classNumberBranch in context.ClassNumberBranch
                             on student.ClassNumberBranchId equals classNumberBranch.Id
                             join institution in context.Institution
                             on student.InstitutionId equals institution.Id
                             where student.InstitutionId == institutionId
                             select new DisplayStudentDto
                             {
                                 ClassBranch = classNumberBranch.ClassBranch,
                                 ClassName = classNumberBranch.ClassName,
                                 ClassNumberBranchId = student.ClassNumberBranchId,
                                 CreatedDate = student.CreatedDate,
                                 DeletedDate = student.DeletedDate,
                                 Id = student.Id,
                                 InstitutionId = student.InstitutionId,
                                 InstitutionName = institution.InstitutionName,
                                 Name = student.Name,
                                 StudentNumber = student.StudentNumber,
                                 SurName = student.SurName,
                                 UpdatedDate = student.UpdatedDate
                             };
                return await result.ToListAsync();
            }
        }
    }
}
