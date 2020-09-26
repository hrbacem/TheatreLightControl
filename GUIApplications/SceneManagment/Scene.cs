using Lights.EquipmentsKinds;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using Lights.Transport;
using Lights.Comunication;

namespace SceneManagment
{

    namespace SceneController
    {
        public enum Functions
        {
            Linear,
            Discrete,
            Exponential,
            Custom

        }


        public static class ByteTransitionFunction
        {
            public static void SetFunction(MomentOfPart<byte> moment, Functions function,int x = 1, int y =1, int z=1)
            {

                moment.SetTransferFunction((t, s, ev) => { return (byte)((s) * Math.Pow(((double)y / s), (double)t / moment.Duration)); }, Functions.Discrete);
                return;
                switch (function)
                {
                    case Functions.Linear:
                        moment.SetTransferFunction((t, s, ev) => { return (byte)(s + ((ev - s) * t) / (moment.Duration + 1)); }, Functions.Linear);
                        break;

                    case Functions.Discrete:
                        moment.SetTransferFunction((t, s, ev) => { return (byte)(s); }, Functions.Discrete);
                        break;

                    case Functions.Exponential:
                        moment.SetTransferFunction((t, s, ev) => { return (byte)((s)*Math.Pow(((double)y /s),(double)t/moment.Duration)); }, Functions.Discrete);
                        break;
                    default:
                    case Functions.Custom:
                        moment.SetTransferFunction((t, s, ev) => { return (byte)(s + ((ev - s) * t) / (moment.Duration + 1)); }, Functions.Custom);
                        break;
                }

            }
        }

        public delegate T calculateState<T>(long milisecond, T startValue, T endValue);

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        public class MomentOfPart<T>
        {
            public T EndValue { get; set; }
            public long Duration { get; internal set; }
            calculateState<T> Calculate;
            public Stopwatch Timer;
            Functions TypeOfFunction;


            public struct StoreMomentOfPart<T>
            {
                public T EndValue;
                public long Duration;
                public Functions TypeOfFunction;
            }

            public StoreMomentOfPart<T> Store()
            {
                return new StoreMomentOfPart<T>()
                {
                    EndValue = this.EndValue,
                    Duration = this.Duration,
                    TypeOfFunction = this.TypeOfFunction
                };
            }

            public static MomentOfPart<T> Load(StoreMomentOfPart<T> value, Stopwatch sw)
            {
                var moment = new MomentOfPart<T>(value.EndValue, value.Duration, sw);

                //ByteTransitionFunction.SetFunction((MomentOfPart<byte>)moment, value.TypeOfFunction);
                return moment;
            }

            long StartTime;
            long EndTime;
            bool isOver = false;
            bool isStart = false;
            public bool IsOver { get => isOver; }
            T StartValue;


            public void SetTransferFunction(calculateState<T> calculateFinalState, Functions type)
            {
                Calculate = calculateFinalState;
                TypeOfFunction = type;
            }

            //Stop and Start
            bool isStop = false;
            public long Gone { get; internal set; }
            T StopValue;

            /// <summary>
            /// Constructor setting basic data -> MomentOfPart is imutable  
            /// </summary>
            /// <param name="finalState">Final value of equipment </param>
            /// <param name="duration">Duration of milisecond </param>
            /// <param name="calculateFinalState">Client function calculing change of value </param>
            /// <param name="timer">Class reuse Timer to avoid unneccesarry garbage</param>
            public MomentOfPart(T finalState, long duration, Stopwatch timer)
            {
                this.EndValue = finalState;
                this.Duration = duration;
                this.Calculate = (t, s, ev) => { return ev; };
                this.Timer = timer;
            }

            /// <summary>
            /// Restart state and start again
            /// </summary>
            /// <param name="startValue"></param>
            public void Restart(T startValue)
            {
                this.StartValue = startValue;
                StartTime = Timer.ElapsedMilliseconds;
                EndTime = StartTime + Duration;
                isOver = false;
                isStart = true;
            }

            /// <summary>
            /// Start this control and continue if was stopped
            /// </summary>
            /// <param name="startValue"></param>
            public void Start(T startValue = default(T))
            {
                if (isStop)
                {
                    StartTime = Timer.ElapsedMilliseconds - Gone;
                    EndTime = StartTime + Duration;
                    isStop = false;
                    isStart = true;
                }
                else
                {
                    Restart(startValue);
                }

            }

            /// <summary>
            /// Stop current progress
            /// </summary>
            public void Stop()
            {
                StopValue = GetValue();
                isStop = true;
                isStart = false;
            }

            /// <summary>
            /// Return actual value
            /// </summary>
            /// <returns></returns>
            public T GetValue()
            {
                if (!isStart) throw new Exception("Not Started");
                if (isOver) return EndValue;
                if (isStop) return StopValue;
                long actualTime = Timer.ElapsedMilliseconds;
                if (actualTime > EndTime)
                {
                    isOver = true;
                    return EndValue;
                }
                Gone = actualTime - StartTime;
                return Calculate.Invoke(Gone, StartValue, EndValue);
            }

        }

        public interface IPlayable
        {
            void Start();
            void Restart();
            void Stop();

            double State { get; }

            long Duration { get; }
            void UpdateState();

            bool IsActive { get; }
        }

        public delegate void updateMembers<T>(T value);
        public delegate T startValue<T>();

        public interface ISceneMember<T>
        {
            T ActualValue { get; set; }


        }


        public class ByteSceneMember : ISceneMember<byte>
        {
            public byte ActualValue { get => State.Parts.Data[Position]; set => State.Parts.Data[Position] = value; }

            public IState State { get; internal set; }

            public int Position { get; internal set; }

            public ByteSceneMember(IState state, int pos)
            {
                if(state == null) throw new ArgumentNullException();
                if (state.Parts.Data.Length <= pos) throw new ArgumentException();
                this.State = state;
                Position = pos;
            }



            public override string ToString()
            {
                return this.State.Id.ToString() + " " + Position.ToString();
            }

            public override bool Equals(object obj)
            {
                if (obj is ByteSceneMember)
                {
                    ByteSceneMember ob = (ByteSceneMember)obj;
                    if (ob.Position != this.Position) return false;
                    if (!ob.State.Equals(this.State)) return false;
                    return true;
                }
                return false;
            }

            public bool Equals(ByteSceneMember obj)
            {


                if (obj.Position != this.Position) return false;
                if (!obj.State.Equals(this.State)) return false;
                return true;

            }

            public struct StoreByteSceneMember
            {
                public ID ID;
                public int position;
            }
            public static ByteSceneMember Load(StoreByteSceneMember store, Dictionary<IID, IState> data)
            {
                if (!data.ContainsKey(store.ID)) return null;
                var item = data[store.ID];
                if (item == null) return null;
                return new ByteSceneMember(item, store.position);

            }

            public StoreByteSceneMember Store()
            {
                return new StoreByteSceneMember()
                {
                    position = this.Position,
                    ID = (ID)this.State.Id

                };

            }
        }

        public static class DataMembersManager
        {
            public static Dictionary<IID, IState> Data = null;
            public static bool IsFilled = false;
            public static void Fill(ComunicationClass com)
            {               
                Data = com.Data;
                IsFilled = true;
            }
        }


        public class SceneOfGroup<T> : IPlayable
        {
            public List<MomentOfPart<T>> StatesDuringScene;
            public Stopwatch ReferenceTimer;
            public List<ISceneMember<T>> Members;
            public updateMembers<T> Update;
            
            startValue<T> ValueOnStart;

            public struct StoreSceneOfGroup<T>
            {
                public MomentOfPart<T>.StoreMomentOfPart<T>[] StatesDuringScene;       
                public ByteSceneMember.StoreByteSceneMember[] Members;
                public bool Repeatable;
            }

            public StoreSceneOfGroup<T> Store()
            {
                var scene =  new StoreSceneOfGroup<T>()
                {
                    Repeatable = this.Repeatable,
                    StatesDuringScene = new MomentOfPart<T>.StoreMomentOfPart<T>[this.StatesDuringScene.Count],
                    Members = new ByteSceneMember.StoreByteSceneMember[this.Members.Count]
                };

                for (int i = 0; i < StatesDuringScene.Count; i++)
                {
                    scene.StatesDuringScene[i] = StatesDuringScene[i].Store();
                }

                for (int i = 0; i < Members.Count; i++)
                {
                    scene.Members[i] = ((ByteSceneMember)Members[i]).Store();
                }

                return scene;

            }

            public static SceneOfGroup<T> Load(StoreSceneOfGroup<T> scene, updateMembers<T> Update)
            {
                Stopwatch sw = new Stopwatch();
                var states = new List<MomentOfPart<T>>();
                for (int i = 0; i < scene.StatesDuringScene.Length; i++)
                {
                    states.Add(MomentOfPart<T>.Load(scene.StatesDuringScene[i],sw));
                    
                }
                var members= new List<ISceneMember<T>>();
                
                var database = DataMembersManager.Data;
                
                for (int i = 0; i < scene.Members.Length; i++)
                {
                    
                    ISceneMember<T> item = (ISceneMember<T>)ByteSceneMember.Load(scene.Members[i], database);
                    if (item != null)
                    members.Add(item);
                    
                }
                SceneOfGroup<T> loaded = new SceneOfGroup<T>(states, members, () => { if (members.Count == 0) return default(T); return members.First().ActualValue; },sw,scene.Repeatable);
                loaded.Update = Update;
                return loaded;

            }


            public long Duration { get; internal set; }
            long Gone;
            public double State { get => ((double)(Gone + StatesDuringScene[ActualPosition].Gone)) / Duration; }

            public bool Repeatable { get; set; }

            public bool IsActive { get => !isStop; }

            bool isStop = false;


            int ActualPosition = 0;
            public SceneOfGroup(List<MomentOfPart<T>> scenes, List<ISceneMember<T>> members, startValue<T> valueOnStart,Stopwatch timer, bool repeatable = false)
            {

                Members = members;
                StatesDuringScene = scenes;
                ValueOnStart = valueOnStart;
                ActualPosition = 0;
                Repeatable = repeatable;
                ReferenceTimer = timer;
                foreach (var item in StatesDuringScene)
                {
                    Duration += item.Duration;
                }

            }


            public void Start()
            {
                BeforeStart();
                ReferenceTimer.Start();
                StatesDuringScene[ActualPosition].Start(ValueOnStart.Invoke());
                isStop = false;

            }

           
            public void UpdateState()
            {
                var lastValue = default(T);
                var moment = StatesDuringScene[ActualPosition];

                if (isStop)
                {
                    return;
                }

                //End of scene
                if (ActualPosition == StatesDuringScene.Count - 1)
                {
                    //End of moment
                    if (moment.IsOver)
                    {
                        //If is repeatable -> Restart scene and start again
                        if (Repeatable)
                        {
                            lastValue = moment.GetValue();
                            Gone += moment.Duration;
                            ActualPosition = 0;
                            moment = StatesDuringScene[ActualPosition];
                            moment.Restart(lastValue);
                        }
                        else
                        {
                            // use finish value
                            Update?.Invoke(moment.GetValue());
                            return;
                        }


                    }
                    /*else
                    {
                        Update?.Invoke(moment.GetValue());
                        return;
                    }*/
                }

                if (moment.IsOver)
                {
                    Gone += moment.Duration;
                    ActualPosition++;
                    lastValue = moment.GetValue();
                    moment = StatesDuringScene[ActualPosition];
                    moment.Restart(lastValue);
                }

                
                {
                    {
                            if (Members.Count > 0)
                                foreach (var item in Members)
                                {
                                    item.ActualValue = moment.GetValue();
                                };
                        
                    };
                }

                Update?.Invoke(moment.GetValue());

            }

            void BeforeStart()
            {
                Duration = 0;
                foreach (var item in StatesDuringScene)
                {
                    Duration += item.Duration;
                }
            }

            public void Restart()
            {
                BeforeStart();
                ActualPosition = 0;
                var moment = StatesDuringScene[ActualPosition];
                moment.Restart(ValueOnStart.Invoke());
                Gone = 0;
                isStop = false;
            }

            public void Stop()
            {
                if (isStop) return;
                isStop = true;
                StatesDuringScene[ActualPosition].Stop();
            }
        }

        public class OneScene : IPlayable
        {
            public bool IsStart { get; internal set; }
            public bool IsStop { get; internal set; }

            public string Name { get; set; }

            public bool IsActive { get => IsStart; }
            public double State { get => longestScene.State; }

            public List<IPlayable> SubScenes = new List<IPlayable>();
            public long Duration { get => longestScene.Duration; }
            IPlayable longestScene;

            public OneScene(List<IPlayable> scenes, string name = "Notdefined")
            {
                SubScenes = scenes;
                IsStart = false;
                Name = name;

                //Get Reference Longest subscene
                long longest = 0;
                foreach (IPlayable item in scenes)
                {
                    if (item.Duration > longest)
                    {
                        longestScene = item;
                    }
                }

            }
            public void Restart()
            {
                foreach (var item in SubScenes)
                {
                    item.Restart();
                }
                IsStart = true;
            }

            public void Start()
            {
                
                foreach (var item in SubScenes)
                {
                    item.Start();
                    
                }
                IsStart = true;
            }

            public void Stop()
            {
                foreach (var item in SubScenes)
                {
                    item.Stop();
                }
                IsStart = false;
            }

            public void UpdateState()
            {
                if (!IsStart) return;
                foreach (var item in SubScenes)
                {
                    item.UpdateState();
                }
            }
            
            public struct StoreOneScene
            {
                public string Name;
                public SceneOfGroup<byte>.StoreSceneOfGroup<byte>[] SubScenes;
            }
            public StoreOneScene Store()
            {
                var os = new StoreOneScene()
                {
                    Name = this.Name,
                    SubScenes = new SceneOfGroup<byte>.StoreSceneOfGroup<byte>[this.SubScenes.Count]
                };
                for (int i = 0; i < SubScenes.Count; i++)
                {
                    os.SubScenes[i] = ((SceneOfGroup<byte>)SubScenes[i]).Store();
                }
                return os;
            }

            public static OneScene Load(StoreOneScene stored, updateMembers<byte> Update)
            {
                List<IPlayable> scenes = new List<IPlayable>();
                foreach (var item in stored.SubScenes)
                {
                    scenes.Add(SceneOfGroup<byte>.Load(item,Update));
                }
                 
                var os = new OneScene(scenes, stored.Name);
                return os;
            }
        }

    }




}
