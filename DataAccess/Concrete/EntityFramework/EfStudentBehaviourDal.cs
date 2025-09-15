using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using DataAccess.Concrete.Context;
using Entity.Concrete;
using Entity.Dto.StudentBehaviourDtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfStudentBehaviourDal : EfBaseRepository<StudentBehaviour, DataContext>, IStudentBehaviourDal
    {
        public async Task<List<DisplayStudentBehaviourDto>> GetListByBehaviourId(int behaviourId)
        {
            using (var context = new DataContext()) 
            {
                var result = from student in context.Student
                             join studentBehaviour in context.StudentBehaviour
                             on student.Id equals studentBehaviour.StudentId
                             join behaviour in context.Behaviour
                             on studentBehaviour.BehaviourId equals behaviour.Id
                             join behaviourType in context.BehaviourType
                             on studentBehaviour.BehaviourTypeId equals behaviourType.Id
                             join teacher in context.Teacher
                             on studentBehaviour.TeacherId equals teacher.Id
                             join classNumberBranch in context.ClassNumberBranch
                             on student.ClassNumberBranchId equals classNumberBranch.Id
                             where studentBehaviour.BehaviourId == behaviourId
                             select new DisplayStudentBehaviourDto
                             {
                                 BehaviourId=behaviour.Id,
                                 BehaviourName=behaviour.BehaviourName,
                                 BehaviourTypeId=behaviourType.Id,
                                 BehaviourTypeName =behaviourType.BehaviourTypeName,
                                 CreatedDate=(DateTime)studentBehaviour.CreatedDate,
                                 DeletedDate=(DateTime)studentBehaviour.DeletedDate,
                                 Status=studentBehaviour.Status,
                                 StudentBranchName=classNumberBranch.ClassBranch,
                                 StudentClassName=classNumberBranch.ClassName,
                                 StudentId=studentBehaviour.StudentId,
                                 StudentName=student.Name,
                                 StudentSurname=student.SurName,
                                 TeacherId=studentBehaviour.TeacherId,
                                 TeacherName=teacher.Name,
                                 TeacherSurname=teacher.SurName,
                                 UpdatedDate=(DateTime)studentBehaviour.UpdatedDate
                             };
                return await result.ToListAsync();
            }
        }

        public async Task<List<DisplayStudentBehaviourDto>> GetListByStudentId(int studentId)
        {
            using (var context = new DataContext())
            {
                var result = from student in context.Student
                             join studentBehaviour in context.StudentBehaviour
                             on student.Id equals studentBehaviour.StudentId
                             join behaviour in context.Behaviour
                             on studentBehaviour.BehaviourId equals behaviour.Id
                             join behaviourType in context.BehaviourType
                             on studentBehaviour.BehaviourTypeId equals behaviourType.Id
                             join teacher in context.Teacher
                             on studentBehaviour.TeacherId equals teacher.Id
                             join classNumberBranch in context.ClassNumberBranch
                             on student.ClassNumberBranchId equals classNumberBranch.Id
                             where studentBehaviour.StudentId == studentId
                             select new DisplayStudentBehaviourDto
                             {
                                 BehaviourId = behaviour.Id,
                                 BehaviourName = behaviour.BehaviourName,
                                 BehaviourTypeId = behaviourType.Id,
                                 BehaviourTypeName = behaviourType.BehaviourTypeName,
                                 CreatedDate = (DateTime)studentBehaviour.CreatedDate,
                                 DeletedDate = (DateTime)studentBehaviour.DeletedDate,
                                 Status = studentBehaviour.Status,
                                 StudentBranchName = classNumberBranch.ClassBranch,
                                 StudentClassName = classNumberBranch.ClassName,
                                 StudentId = studentBehaviour.StudentId,
                                 StudentName = student.Name,
                                 StudentSurname = student.SurName,
                                 TeacherId = studentBehaviour.TeacherId,
                                 TeacherName = teacher.Name,
                                 TeacherSurname = teacher.SurName,
                                 UpdatedDate = (DateTime)studentBehaviour.UpdatedDate
                             };
                return await result.ToListAsync();
            }
        }

        public async Task<List<DisplayStudentBehaviourDto>> GetListByStudentIdAndTeacherId(int studentId, int teacherId)
        {
            using (var context = new DataContext())
            {
                var result = from student in context.Student
                             join studentBehaviour in context.StudentBehaviour
                             on student.Id equals studentBehaviour.StudentId
                             join behaviour in context.Behaviour
                             on studentBehaviour.BehaviourId equals behaviour.Id
                             join behaviourType in context.BehaviourType
                             on studentBehaviour.BehaviourTypeId equals behaviourType.Id
                             join teacher in context.Teacher
                             on studentBehaviour.TeacherId equals teacher.Id
                             join classNumberBranch in context.ClassNumberBranch
                             on student.ClassNumberBranchId equals classNumberBranch.Id
                             where studentBehaviour.StudentId == studentId && studentBehaviour.TeacherId == teacherId
                             select new DisplayStudentBehaviourDto
                             {
                                 BehaviourId = behaviour.Id,
                                 BehaviourName = behaviour.BehaviourName,
                                 BehaviourTypeId = behaviourType.Id,
                                 BehaviourTypeName = behaviourType.BehaviourTypeName,
                                 CreatedDate = (DateTime)studentBehaviour.CreatedDate,
                                 DeletedDate = (DateTime)studentBehaviour.DeletedDate,
                                 Status = studentBehaviour.Status,
                                 StudentBranchName = classNumberBranch.ClassBranch,
                                 StudentClassName = classNumberBranch.ClassName,
                                 StudentId = studentBehaviour.StudentId,
                                 StudentName = student.Name,
                                 StudentSurname = student.SurName,
                                 TeacherId = studentBehaviour.TeacherId,
                                 TeacherName = teacher.Name,
                                 TeacherSurname = teacher.SurName,
                                 UpdatedDate = (DateTime)studentBehaviour.UpdatedDate
                             };
                return await result.ToListAsync();
            }
        }
    }
}
