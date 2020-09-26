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
    public partial class SceneEditor : Form
    {
        public SceneEditor(List<OneScene> script, ComunicationClass com)
        {
            InitializeComponent();
            Script = script;
            Communication = com;
            fillScene();
            
        }

        List<OneScene> Script;
        ComunicationClass Communication;


        public void fillScene()
        {
            if (!Script.Any()) return;
            foreach (var item in Script)
            {
                
                this.scriptPlayerList1.AddControll(new EditableScene(item,Communication));

            }
        }

        private void addSceneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OneScene os;
            Stopwatch sw = new Stopwatch();
            
            List<IPlayable> parts = new List<IPlayable>();

            
            List<MomentOfPart<byte>> list = new List<MomentOfPart<byte>>();
            MomentOfPart<byte> mp1 = new MomentOfPart<byte>(0, 3000, sw);
            ByteTransitionFunction.SetFunction(mp1, Functions.Linear);
            list.Add(mp1);

            List<ISceneMember<byte>> mem = new List<ISceneMember<byte>>();
            SceneOfGroup<byte>  scene1 = new SceneOfGroup<byte>(list, mem, () => { if (mem.Count == 0) return 0; return mem.First().ActualValue; }, sw);
            parts.Add(scene1);

            updateMembers<byte> updator = (v) =>
            {
                Communication.DataCFO = true;
            };
            scene1.Update = updator;
            os = new OneScene(parts, "New Created");






            var item = os;
            this.Script.Add(item);
            this.scriptPlayerList1.AddControll(new EditableScene(item, Communication));
        }
    }
}
