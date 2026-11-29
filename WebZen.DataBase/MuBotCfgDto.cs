using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MU.DataBase
{
    [Table("MuBotCfg")]
    public class MuBotCfgDto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MuBotCfgId { get; set; }
        public int CharacterId { get; set; }

        [Column(TypeName = "VARBINARY(257)")]
        [MaxLength(257)]
        public byte[] Data { get; set; }
    }
}
