using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator2
{
    public class StandardWidgetFactory : IWidgetFactory
    {
        public static int CreationCount = 0;

        public IWidget CreateButton(ButtonConfig config)
        {
            CreationCount++;
            return new ButtonWidget(config);
        }

        public IWidget CreateCustom(string name)
        {
            CreationCount++;
            return new CustomWidget(name);
        }
    }
}
