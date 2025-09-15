using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using DataAccess.Concrete.Context;
using Entity.Concrete;
using Entity.Dto.ParentDtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfParentDal : EfBaseRepository<Parent, DataContext>, IParentDal
    {
        public async Task<List<DisplayParentDto>> GetListInstitutionId(int institutionId)
        {
            using (var context=new DataContext())
            {
                var result = from parent in context.Parent
                             join student in context.Student
                             on parent.StudentId equals student.Id
                             join classNumberBranch in context.ClassNumberBranch
                             on student.ClassNumberBranchId equals classNumberBranch.Id
                             join institution in context.Institution
                             on student.InstitutionId equals institution.Id
                             where institution.Id == institutionId
                             select new DisplayParentDto { 
                                 Id = parent.Id,
                                 ClassBranch=classNumberBranch.ClassBranch,
                                 ClassName=classNumberBranch.ClassName,
                                 ClassNumberBranchId=classNumberBranch.Id,
                                 InstitutionId=institutionId,
                                 Name=parent.Name,
                                 Phone=parent.Phone,
                                 StudentId=student.Id,
                                 StudentName=student.Name,
                                 StudentSurname=student.SurName,
                                 SurName=parent.SurName,
                                 StudentNumber=student.StudentNumber
                             };
                return await result.ToListAsync();

            }
        }

        public async Task<List<DisplayParentDto>> GetListInstitutionIdAndClassNumberBranchId(int institutionId, int classNumberBranchId)
        {
            using (var context = new DataContext())
            {
                var result = from parent in context.Parent
                             join student in context.Student
                             on parent.StudentId equals student.Id
                             join classNumberBranch in context.ClassNumberBranch
                             on student.ClassNumberBranchId equals classNumberBranch.Id
                             join institution in context.Institution
                             on student.InstitutionId equals institution.Id
                             where institution.Id == institutionId && classNumberBranch.Id==classNumberBranchId
                             select new DisplayParentDto
                             {
                                 Id = parent.Id,
                                 ClassBranch = classNumberBranch.ClassBranch,
                                 ClassName = classNumberBranch.ClassName,
                                 ClassNumberBranchId = classNumberBranch.Id,
                                 InstitutionId = institutionId,
                                 Name = parent.Name,
                                 Phone = parent.Phone,
                                 StudentId = student.Id,
                                 StudentName = student.Name,
                                 StudentSurname = student.SurName,
                                 SurName = parent.SurName,
                                 StudentNumber = student.StudentNumber
                             };
                return await result.ToListAsync();

            }
        }
    }
}
