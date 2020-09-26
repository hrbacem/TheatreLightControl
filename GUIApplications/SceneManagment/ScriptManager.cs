using GuiComponents;
using Lights.Comunication;
using Lights.Parsers;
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
using WeifenLuo.WinFormsUI.Docking;


namespace SceneManagment
{
    public partial class ScriptManager :  DockContent
    {

        ComunicationClass ScriptPlayer;
        List<OneScene> ActualScript;
        List<PlayerControl> Controlers;
        public ScriptManager(ComunicationClass player)
        {
            InitializeComponent();
            ScriptPlayer = player;
            DataMembersManager.Fill(player);
            timer1.Start();
            
            Controlers = new List<PlayerControl>();
           

            ActualScript = new List<OneScene>(); //Demo();

            Initialize = true;
            CreateScript();
        }

       

        private void timer1_Tick(object sender, EventArgs e)
        {
            this.UpdateStates();
            CreateScript();

        }

   

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var edit = new SceneEditor(ActualScript,ScriptPlayer);
            edit.Show();
        }






       


        public void makeDemo(ComunicationClass player)
        {
            
            Controlers = new List<PlayerControl>();
            ScriptPlayer = player;

            ActualScript = new List<OneScene>(); //Demo();
            
            Initialize = true;
            CreateScript();

        }

        public void CreateScript()
        {
            if (ActualScript.Count == Controlers.Count) return;
            Controlers.Clear();

            this.scriptPlayerList2.Children.Clear();


            foreach (var item in ActualScript)
            {

                PlayerControl controller = new PlayerControl();
                controller.SetName(item.Name);

                controller.Reference = item;
                controller.Start = (s, e) => { item.Start(); };
                controller.Stop = (s, e) => { item.Stop(); };
                controller.Reset = (s, e) => { item.Restart(); };
                controller.Width = 800;
                controller.Height = 200;

                foreach (var sub in item.SubScenes)
                {
                    PlayerControl subcontroller = new PlayerControl();
                    subcontroller.Start = (s, e) => { sub.Start(); };
                    subcontroller.Stop = (s, e) => { sub.Stop(); };
                    subcontroller.Reset = (s, e) => { sub.Restart(); };
                    subcontroller.Reference = sub;
                    subcontroller.Width = 800;
                    subcontroller.Height = 200;

                    controller.AddMember(subcontroller);
                }


                controller.RefreshView +=
                   () =>
                   {
                       controller.ProgressSetter.Value = controller.ProgressSetter.Maximum * (controller.Reference.State);
                       foreach (PlayerControl member in controller.Members)
                       {
                           member.ProgressSetter.Value = member.ProgressSetter.Maximum * (member.Reference.State);
                       }
                   };

                controller.RefreshView();

                this.scriptPlayerList2.AddControll(((System.Windows.Controls.UserControl)controller));
                Controlers.Add(controller);
                


            }
            
        }


        public void UpdateStates()
        {
            if (!Initialize) return;

            foreach (var item in Controlers)
            {
                item.RefreshView?.Invoke();
                if (item.Reference.IsActive) item.Reference.UpdateState();
            }

        }



        bool Initialize = false;



        public List<OneScene> DEMO()
        {
            OneScene os;
            Stopwatch sw = new Stopwatch();
            sw.Start();
            List<IPlayable> parts = new List<IPlayable>();

            SceneOfGroup<byte> scene1;
            List<MomentOfPart<byte>> list = new List<MomentOfPart<byte>>();
            MomentOfPart<byte> mp1 = new MomentOfPart<byte>(0, 3000,  sw);

            ByteTransitionFunction.SetFunction(mp1, Functions.Linear);
            list.Add(mp1);
            MomentOfPart<byte> mp2 = new MomentOfPart<byte>(255, 3000,  sw);
            ByteTransitionFunction.SetFunction(mp2, Functions.Linear);
            list.Add(mp2);

            
            List<ISceneMember<byte>> mem = new List<ISceneMember<byte>>();
            scene1 = new SceneOfGroup<byte>(list,mem, () => { if (mem.Count == 0) return 0; return mem.First().ActualValue; },sw);
            parts.Add(scene1);
            
            updateMembers<byte> updator = (v) =>
            {
                ScriptPlayer.DataCFO = true;
            };
            scene1.Update = updator;
            os = new OneScene(parts,"Tester");

            List<OneScene> script = new List<OneScene>();
            script.Add(os);
           
            return script;
            /*
            SceneOfGroup<byte> scene2;
            List<MomentOfPart<byte>> list2 = new List<MomentOfPart<byte>>();
            MomentOfPart<byte> mp12 = new MomentOfPart<byte>(0, 6000, (t, s, e) => { return (byte)(s + ((e - s) * t) / 6000); }, sw);
            list2.Add(mp12);
            MomentOfPart<byte> mp22 = new MomentOfPart<byte>(255, 6000, (t, s, e) => { return (byte)(s + ((e - s) * t) / 6000); }, sw);
            list2.Add(mp22);

            updateMembers<byte> updator2 = (v) =>
            {
                if (ScriptPlayer.Data.Count > 0)
                    foreach (var item in ScriptPlayer.Data)
                    {
                        item.Value.Parts.Data[0] = v;
                    };
                ScriptPlayer.DataCFO = true;
            };
            scene2 = new SceneOfGroup<byte>(updator2, list2, () => { return ScriptPlayer.Data.Values.First().Parts.Data[0]; });
            parts.Add(scene2);
            ///
            SceneOfGroup<byte> scene3;
            List<MomentOfPart<byte>> list3 = new List<MomentOfPart<byte>>();
            MomentOfPart<byte> mp13 = new MomentOfPart<byte>(0, 9000, (t, s, e) => { return (byte)(s + ((e - s) * t) / 9000); }, sw);
            list3.Add(mp13);
            MomentOfPart<byte> mp23 = new MomentOfPart<byte>(255, 9000, (t, s, e) => { return (byte)(s + ((e - s) * t) / 9000); }, sw);
            list3.Add(mp23);

            updateMembers<byte> updator3 = (v) =>
            {
                if (ScriptPlayer.Data.Count > 0)
                    foreach (var item in ScriptPlayer.Data)
                    {
                        item.Value.Parts.Data[2] = v;
                    };
                ScriptPlayer.DataCFO = true;
            };
            scene3 = new SceneOfGroup<byte>(updator3, list3, () => { return ScriptPlayer.Data.Values.First().Parts.Data[2]; });


            parts.Add(scene3);
            ///

            scene1.Repeatable = false;
            scene2.Repeatable = true;
            scene3.Repeatable = true;

            
            script.Add(os);
            script.Add(os);
            script.Add(os);
            script.Add(os);
            script.Add(os);
            //Second Scene
            OneScene osX;
            Stopwatch swX = new Stopwatch();
            swX.Start();
            List<IPlayable> partsX = new List<IPlayable>();

            SceneOfGroup<byte> scene1X;
            List<MomentOfPart<byte>> listX = new List<MomentOfPart<byte>>();
            MomentOfPart<byte> mp1X = new MomentOfPart<byte>(0, 30000, (t, s, e) => { return (byte)(s + ((e - s) * t) / 30000); }, swX);
            listX.Add(mp1X);
            MomentOfPart<byte> mp2X = new MomentOfPart<byte>(255, 9000, (t, s, e) => { return (byte)(s + ((e - s) * t) / 9000); }, swX);
            listX.Add(mp2X);

            updateMembers<byte> updatorX = (v) =>
            {
                if (ScriptPlayer.Data.Count > 0)
                    foreach (var item in ScriptPlayer.Data)
                    {
                        item.Value.Parts.Data[1] = v;
                    };
                ScriptPlayer.DataCFO = true;
            };
            scene1X = new SceneOfGroup<byte>(updatorX, listX, () => { return ScriptPlayer.Data.Values.First().Parts.Data[1]; });
            partsX.Add(scene1X);
            ///
            SceneOfGroup<byte> scene2X;
            List<MomentOfPart<byte>> list2X = new List<MomentOfPart<byte>>();
            MomentOfPart<byte> mp12X = new MomentOfPart<byte>(0, 12000, (t, s, e) => { return (byte)(s + ((e - s) * t) / 12000); }, swX);
            list2X.Add(mp12X);
            MomentOfPart<byte> mp22X = new MomentOfPart<byte>(255, 20000, (t, s, e) => { return (byte)(s + ((e - s) * t) / 20000); }, swX);
            list2X.Add(mp22X);

            updateMembers<byte> updator2X = (v) =>
            {
                if (ScriptPlayer.Data.Count > 0)
                    foreach (var item in ScriptPlayer.Data)
                    {
                        item.Value.Parts.Data[0] = v;
                    };
                ScriptPlayer.DataCFO = true;
            };
            scene2X = new SceneOfGroup<byte>(updator2X, list2X, () => { return ScriptPlayer.Data.Values.First().Parts.Data[0]; });
            partsX.Add(scene2X);
            ///
            SceneOfGroup<byte> scene3X;
            List<MomentOfPart<byte>> list3X = new List<MomentOfPart<byte>>();
            MomentOfPart<byte> mp13X = new MomentOfPart<byte>(0, 20000, (t, s, e) => { return (byte)(s + ((e - s) * t) / 20000); }, swX);
            list3X.Add(mp13X);
            MomentOfPart<byte> mp23X = new MomentOfPart<byte>(255, 14000, (t, s, e) => { return (byte)(s + ((e - s) * t) / 14000); }, swX);
            list3X.Add(mp23X);

            updateMembers<byte> updator3X = (v) =>
            {
                if (ScriptPlayer.Data.Count > 0)
                    foreach (var item in ScriptPlayer.Data)
                    {
                        item.Value.Parts.Data[2] = v;
                    };
                ScriptPlayer.DataCFO = true;
            };
            scene3X = new SceneOfGroup<byte>(updator3X, list3X, () => { return ScriptPlayer.Data.Values.First().Parts.Data[2]; });


            partsX.Add(scene3X);
            ///

            scene1X.Repeatable = false;
            scene2X.Repeatable = true;
            scene3X.Repeatable = true;

            osX = new OneScene(partsX);


            script.Add(osX);

            */



        }

        private void storeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(FileManager.loadNotEmptyFileName(out string fileName))
            {
                var preStored = new List<OneScene.StoreOneScene>(ActualScript.Count);
                foreach (var item in ActualScript)
                {
                    preStored.Add(item.Store());
                }
                ParserJsonList<OneScene.StoreOneScene>.TrySave(fileName,preStored);
                return;
            }
            MessageBox.Show("Empty name");
        }

        private void loasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (FileManager.loadExistFileName(out string fileName))
            {
                ParserJsonList<OneScene.StoreOneScene>.TryLoad(fileName, out List<OneScene.StoreOneScene> PreLoad);
                if(PreLoad == null)
                {
                    MessageBox.Show("Wrong or empty script!");
                    return;
                }
                ActualScript.Clear();
                foreach (var item in PreLoad)
                {
                    ActualScript.Add(OneScene.Load(item, (v) =>
                    {
                        ScriptPlayer.DataCFO = true;
                    }));
                }
            }

        }

    }
}
