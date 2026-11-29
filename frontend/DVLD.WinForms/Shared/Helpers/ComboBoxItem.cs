using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.WinForms.Shared.Helpers
{
    public record ComboBoxItem
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;


    }


}
