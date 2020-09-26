using Lights.Comunication;
using SceneManagment.SceneController;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SceneManagment
{
    public partial class MomentEditor: Form
    {
        OneScene Scene;
        ComunicationClass Communication;
        public MomentEditor(OneScene scene, ComunicationClass com)
        {
            InitializeComponent();
            Scene = scene;
            Communication = com;
            fillTable();
            
        }

        private void fillTable()
        {
            if (Scene == null) return;
            if(Scene.SubScenes.Any())
            foreach (var item in Scene.SubScenes)
            {
                    timetableCreator ttc = new timetableCreator((SceneOfGroup<byte>)item,Communication);
                    this.scriptPlayerList1.AddControll(ttc);

            }
            this.Text += Scene.SubScenes.Count;
        }

        private void MomentEditor_Load(object sender, EventArgs e)
        {

        }

        private void MomentEditor_FormClosing(object sender, FormClosingEventArgs e)
        {
            return;
            if (this.scriptPlayerList1 == null) return;
            foreach (var item in this.scriptPlayerList1.Children)
            {
                if(item is timetableCreator)
                {
                    //((timetableCreator)item).Save();
                }
            }
        }

        private void addMomentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SceneOfGroup<byte> scene1;
            Stopwatch sw = new Stopwatch();
            List<MomentOfPart<byte>> list = new List<MomentOfPart<byte>>();
            MomentOfPart<byte> mp1 = new MomentOfPart<byte>(0, 3000, sw);
            ByteTransitionFunction.SetFunction(mp1, Functions.Linear);
            
            list.Add(mp1);
            List<ISceneMember<byte>> members = new List<ISceneMember<byte>>();
            
            scene1 = new SceneOfGroup<byte>( list,members, () => { if (members.Count == 0) return 0;  return members.First().ActualValue; },sw);
            
            scene1.Update = (v) =>
            {
                Communication.DataCFO = true;
            };


            this.Scene.SubScenes.Add(scene1);
            timetableCreator ttc = new timetableCreator((SceneOfGroup<byte>)scene1,Communication);
            this.scriptPlayerList1.AddControll(ttc);
            this.Text += Scene.SubScenes.Count;
        }

        List<ByteSceneMember> usedMembers = new List<ByteSceneMember>();
        internal void logMemberAsUse(ByteSceneMember member)
        {

        }

    }
}
