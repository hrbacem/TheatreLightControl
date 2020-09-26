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

    public delegate void RefresherView();


    /// <summary>
    /// Interaction logic for PlayerControl.xaml
    /// </summary>
    public partial class PlayerControl : UserControl
    {
        public PlayerControl()
        {
            InitializeComponent();
        }

        public IPlayable Reference;

        public System.Windows.Controls.ProgressBar ProgressSetter { get => Progress; }
        public System.Windows.RoutedEventHandler Start { set { start.Click += value; } }
        public System.Windows.RoutedEventHandler Stop { set { stop.Click += value; } }
        public System.Windows.RoutedEventHandler Reset { set { reset.Click += value; } }

        public RefresherView RefreshView;

        public void AddMember(UserControl member)
        {
            box.Items.Add(member);
        }

        public ItemCollection Members { get => box.Items; }

        public void SetName(string name)
        {
            Name.Content = name;
        }
    }
}
