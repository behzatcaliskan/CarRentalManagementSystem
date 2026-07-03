using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace RepositUnitWorkApp.Model
{
    public class ActivityLog
    {
        [Key]
        public int Id { get; set; }

        public string UserFullName { get; set; } = string.Empty;

        public string UserEmail { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public string Process { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string ControllerName { get; set; } = string.Empty;

        public string ActionName { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}