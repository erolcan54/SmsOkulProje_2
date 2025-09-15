using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Abstract
{
    internal class IUpdatedEntity
    {
        int? UpdatedUserId { get; set; }
        DateTime UpdatedDate { get; set; }
    }
}
