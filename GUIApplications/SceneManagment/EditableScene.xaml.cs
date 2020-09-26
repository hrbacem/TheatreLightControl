using Lights.Comunication;
using SceneManagment.SceneController;
using System;
using System.Collections.Generic;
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
    /// Interaction logic for EditableScene.xaml
    /// </summary>
    public partial class EditableScene : UserControl
    {
        public EditableScene(OneScene scene, ComunicationClass com)
        {
            InitializeComponent();
            Scene = scene;
            text.Text = Scene.Name;
            Communication = com;
        }

        OneScene Scene;
        ComunicationClass Communication; 

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (Scene == null) return;
            Scene.Name = text.Text;
        }

        private void Editbtn_Click(object sender, RoutedEventArgs e)
        {
            MomentEditor me = new MomentEditor(this.Scene,Communication);
            me.Show();
        }
    }
}
