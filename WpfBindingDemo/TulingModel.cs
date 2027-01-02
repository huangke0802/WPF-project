using System;
using System.Collections.Generic;
using System.Text;

namespace WpfBindingDemo
{
    public class TulingModel
    {
        public string Name { get; set; }

        public Category CategoryProp { get; set; }
    }

    public enum Category
    {
        Akun,
        Xc,
        Xj
    }

}
