using Lights.Comunication;
using Lights.Transport;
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
    /// Interaction logic for timetableCreator.xaml
    /// </summary>
    public partial class timetableCreator : UserControl
    {
        SceneOfGroup<byte> Moment;
        ComunicationClass Communication;

        public timetableCreator(SceneOfGroup<byte> moment, ComunicationClass com)
        {
            InitializeComponent();
            Moment = moment;
            Communication = com;
            this.Plot.plt.YLabel("TIME");
            this.Plot.plt.XLabel("VALUES");
            this.Repeatable.IsChecked = moment.Repeatable;

            MemberListUpdate();
            ListToMoments(moment.StatesDuringScene);
            CreateGraphLinear();
            this.Height = 450;
            
        }

        //Dictionary<CheckBox, ByteSceneMember> mem = new Dictionary<CheckBox, ByteSceneMember>();

        private void MemberListUpdate()
        {
            //if (Communication == null) return;
            foreach (var item in Communication.Data)
            {
                for (int i = 0; i < item.Value.Parts.Data.Length; i++)
                {
                    var check = new CheckBox();
                    var bs = new ByteSceneMember(item.Value, i);
                    check.Unchecked += (s, e) => { this.Moment.Members.Remove(bs); this.Repeatable.Content = Moment.Members.Count; };
                    check.Checked += (s, e) => { this.Moment.Members.Add(bs); this.Repeatable.Content = Moment.Members.Count; };
                    string name;
                    var pn = new Lights.Parsers.PartNick()
                    {
                        Id = (ID)item.Key,
                        All = false,
                        Offset = i
                        

                    };

                    if (!Communication.Aliases.TryGetNickName(pn, out name))
                        name = item.Key.ToString() + " " + i;
                    else
                        name += "(" + item.Key.ToString() + " " + i + ")";

                    if (this.Moment.Members.Contains(bs))
                        check.IsChecked = true;
                    check.Content = name;
                    this.Members.Items.Add(check);
                }
                
            }
        }

        
        private void CreateGraphLinear()
        {
            this.Plot.plt.Clear();
            
            double dur = 0;
            this.Plot.plt.PlotPoint(0, 0, color: System.Drawing.Color.Red);
            this.Plot.plt.PlotPoint(0, 255, color: System.Drawing.Color.Red);
            double lastX = 0;
            double lastY = 0;
            bool first = true;
            foreach (var item in Moment.StatesDuringScene)
            {
                dur += item.Duration;
                this.Plot.plt.PlotPoint(dur, item.EndValue, color: System.Drawing.Color.Red);
                this.Plot.plt.PlotLine(lastX, lastY, dur, item.EndValue, color: System.Drawing.Color.Red);
                if (first)
                {
                    first = false;
                    this.Plot.plt.PlotLine(lastX, 255, dur, item.EndValue, color: System.Drawing.Color.Red);
                    this.Plot.plt.PlotFill(new double[] { lastX, lastX, dur, lastX }, new double[] { 0, 255, item.EndValue,0 }, lineColor: System.Drawing.Color.OrangeRed,fillColor: System.Drawing.Color.Pink);
                }
                lastX = dur;
                lastY= item.EndValue;
                
            }
            this.Plot.Render();
            

        }


        public timetableCreator()
        {
            InitializeComponent();
           
        }

        private void ListToMoments(List<MomentOfPart<byte>> moments)
        {
            foreach (var item in moments )
            {
                var moment = new MomentManager(item, () => { this.CreateGraphLinear(); });
                this.Data.Children.Add(moment);
                moment.LeftAction += ()=> { left(moment); };
                moment.RightAction += () => { right(moment); };
                moment.DeleteAction += () => {  delete(moment); };
            }
        }

        internal void left(MomentManager mm)
        {
            int i = this.Moment.StatesDuringScene.IndexOf(mm.Moment);
            if (i <= 0) return;
            this.Moment.StatesDuringScene.Remove(mm.Moment);
            this.Moment.StatesDuringScene.Insert(i - 1, mm.Moment);
            this.Data.Children.Remove(mm);
            this.Data.Children.Insert(i - 1, mm);

        }
        internal void delete(MomentManager mm)
        {
            if (this.Data.Children.Count <= 1) return;
            this.Data.Children.Remove(mm);
            this.Moment.StatesDuringScene.Remove(mm.Moment);
        }

        internal void right(MomentManager mm)
        {
            int i = this.Moment.StatesDuringScene.IndexOf(mm.Moment);
            if (i >= this.Moment.StatesDuringScene.Count-1) return;
            this.Moment.StatesDuringScene.Remove(mm.Moment);
            this.Moment.StatesDuringScene.Insert(i + 1, mm.Moment);
            this.Data.Children.Remove(mm);
            this.Data.Children.Insert(i + 1, mm);
        }


        private void Plot_Loaded(object sender, RoutedEventArgs e)
        {

        }

        

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MomentOfPart<byte> newMoment = new MomentOfPart<byte>(0, 1000, this.Moment.ReferenceTimer);
            
            ByteTransitionFunction.SetFunction(newMoment, Functions.Linear);
            Moment.StatesDuringScene.Add(newMoment);
            var newMM = new MomentManager(newMoment, () => { this.CreateGraphLinear(); });
            this.Data.Children.Add(newMM);
            newMM.LeftAction += () => { left(newMM); };
            newMM.RightAction += () => { right(newMM); };
            newMM.DeleteAction += () => { delete(newMM); };
            
            CreateGraphLinear();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

        }

        private void Repeatable_Checked(object sender, RoutedEventArgs e)
        {
            this.Moment.Repeatable = (bool)this.Repeatable.IsChecked;
            
        }
    }
}
