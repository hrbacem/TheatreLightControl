using RealTimeControl;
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
    /// Interaction logic for MomentManager.xaml
    /// </summary>
    public partial class MomentManager : UserControl
    {
        
        public MomentOfPart<byte> Moment { get; internal set; }
        public delegate void UpdatateAction();
        public UpdatateAction UpdateAct;
        public MomentManager(MomentOfPart<byte> moment,UpdatateAction action)
        {
            InitializeComponent();
            Moment = moment;
            UpdateAct += action;
            Time.Value = (ulong)moment.Duration;
            
            

            this.ValueControl.Value= moment.EndValue;
            this.ValueControl.ControlChangedData += UpdataMomemnt;
            
        }

        private void UpdataMomemnt(object s)
        {
            if (Moment == null) return;
            Moment.EndValue = (byte)this.ValueControl.Value;
            UpdateAct?.Invoke();           
        }

        private void TimeUpdate()
        {
            UpdateAct?.Invoke();
        }

        private void Time_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (Moment == null) return;
            if((long)Time.Value>0)
            Moment.Duration = (long)Time.Value;
            UpdateAct?.Invoke();
        }

        private void Time_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Moment == null) return;
            return;
            Moment.Duration = 200;
            UpdateAct?.Invoke();
        }

        public UpdatateAction LeftAction;
        private void LeftB_Click(object sender, RoutedEventArgs e)
        {
            LeftAction?.Invoke();
            UpdateAct?.Invoke();
        }

        public UpdatateAction RightAction;
        private void RightB_Click(object sender, RoutedEventArgs e)
        {
            RightAction?.Invoke();
            UpdateAct?.Invoke();
        }

        public UpdatateAction DeleteAction;
        private void DeleteB_Click(object sender, RoutedEventArgs e)
        {
            DeleteAction?.Invoke();
            UpdateAct?.Invoke();
        }
    }
}
