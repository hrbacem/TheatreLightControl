using Lights.Comunication;
using SceneManagment.SceneController;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SceneManagment
{
    /// <summary>
    /// Interaction logic for ScriptPlayerList.xaml
    /// </summary>
    public partial class ScriptPlayerList : UserControl
    {
        public ScriptPlayerList()
        {
            InitializeComponent();
            Children = this.ListOfScenes.Children;
            
        }

        public UIElementCollection Children { get; internal set; }

        public void AddControll(UserControl us)
        {
            this.ListOfScenes.Children.Add(us);

           
            
        }
        

    }
}
