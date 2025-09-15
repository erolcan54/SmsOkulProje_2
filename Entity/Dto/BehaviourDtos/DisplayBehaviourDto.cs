using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Dto.BehaviourDtos
{
    public class DisplayBehaviourDto
    {
        public int Id { get; set; }
        public string BehaviourName { get; set; }
        public int BehaviourTypeId { get; set; }
        public string BehaviourTypeName { get; set; }
    }
}
