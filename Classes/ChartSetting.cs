using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace APCWeb.Classes
{
    public class MajorGrid
    {
        public Boolean Enabled=true;
        public string LineColor;
        public int LineWidth=1;
    }

    public class Axis
    {
        public bool Enabled = true;
        public string Title= "Axis";
        public string TitleForeColor;
        public string LineColor;
        public int LineWidth = 2;
        public MajorGrid MajorGrid= new MajorGrid();
        public int Minimum=0;
    }

    public class mySeries
    {
        public string ChartType;
        public int BorderWidth=1;
        public string MarkerStyle;
        public int MarkerSize=1;
    }


    public class ChartSetting
    {
        public Axis AxisX= new Axis();
        public Axis AxisY = new Axis();
        public mySeries Series = new mySeries();
        
    }
}