using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Register
{
    public class Register : Control
    {
        static Register ()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(Register), new FrameworkPropertyMetadata(typeof(Register)));
        }
            
    }
}
