using Core.Utilities.Results;
using Entity.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IGenericService<T> where T : new()
    {
        Task<IDataResult<List<T>>> GetListAsync();
        Task<IDataResult<T>> AddAsync(T entity);
        Task<IDataResult<T>> GetByIdAsync(int id);
        Task<IResult> DeleteAsync(int id);
        Task<IResult> UpdateAsync(T entity);
    }
}
