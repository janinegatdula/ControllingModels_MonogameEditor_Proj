using System.Windows.Forms;
using Editor.Engine;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Editor.Editor
{
    public class GameEditor : Game //REPONSIBLE FOR THE INITIALIZATION OF THE GAME EDITOR
    {
        internal Project Project { get; set; } //remove level line, add project

        private GraphicsDeviceManager _graphics;
       

        private FormEditor m_parent; //reference to the windows form

        private SpriteBatch m_spriteBatch;
        private FontController m_fonts;

        RasterizerState m_rasterState = new RasterizerState();
        DepthStencilState m_depthStencilState = new DepthStencilState();

        public GameEditor() //base constructor
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            m_rasterState = new RasterizerState();
            m_rasterState.CullMode = CullMode.None;
            m_depthStencilState = new DepthStencilState();
            m_depthStencilState.DepthBufferEnable = true;
        }

        public GameEditor(FormEditor _parent) : this() //override constructor
        {
            m_parent =_parent; //save argument to local var
            Form gameForm = Control.FromHandle(Window.Handle) as Form; //getting the window handle as a pointer and cast it as form object
            gameForm.TopLevel = false; //independent window
            gameForm.Dock = DockStyle.Fill; //occupies the available area
            gameForm.FormBorderStyle = FormBorderStyle.None; //removes default menuu bar
            m_parent.splitContainer.Panel1.Controls.Add(gameForm); //access the split container, access panel 1, then add the monogame window
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            /*RasterizerState state = new RasterizerState();
            state.CullMode = CullMode.None;
            GraphicsDevice.RasterizerState = state;*/

            base.Initialize();
        }

        protected override void LoadContent()
        {

            // TODO: use this.Content to load your game content here
            m_spriteBatch = new(GraphicsDevice);
            m_fonts = new();
            m_fonts.LoadContent(Content);
        }

        protected override void Update(GameTime gameTime)
        {
            // TODO: Add your update logic here

            if (Project != null)
            {
                Project.Update((float)(gameTime.ElapsedGameTime.TotalMilliseconds / 1000));
                InputController.Instance.Clear();


                var level = Project.CurrentLevel;

                if (level.SelectionUpdated) //put it inside to detect whether a change occured
                {
                    var models = level.GetSelectedModels();

                    if(m_parent.propertyGrid.SelectedObject is Models prevModel)
                    {
                        prevModel.PropertyChanged -= Model_PropertyChanged; 
                    }

                    if (models.Count == 0)
                    {
                        m_parent.propertyGrid.SelectedObject = null;
                    }
                    else if (models.Count > 1) //add models to array
                    {
                        m_parent.propertyGrid.SelectedObjects = models.ToArray();

                        foreach (var model in models)
                        {
                            model.PropertyChanged -= Model_PropertyChanged;
                            model.PropertyChanged += Model_PropertyChanged;
                        }
                    }
                    else
                    {
                        var model = models[0];
                        m_parent.propertyGrid.SelectedObject = model;

                        model.PropertyChanged -= Model_PropertyChanged;
                        model.PropertyChanged += Model_PropertyChanged;

                    }

                    level.SelectionUpdated = false;
                }

                
               
            }

            base.Update(gameTime);
        }



        private void Model_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            //throw new System.NotImplementedException();

            if(m_parent?.propertyGrid != null)
            {
                m_parent.propertyGrid.Refresh();
            }
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            if (Project != null)
            {
                GraphicsDevice.RasterizerState = m_rasterState;
                GraphicsDevice.DepthStencilState = m_depthStencilState;

                Project.Render();
                m_spriteBatch.Begin();
                m_fonts.Draw(m_spriteBatch, 20, InputController.Instance.ToString(), new Vector2(20, 20), Color.White);
                m_fonts.Draw(m_spriteBatch, 16, Project.CurrentLevel.ToString(), new Vector2(20, 80), Color.Yellow);
                m_spriteBatch.End();
            }

            base.Draw(gameTime);
        }

        public void AdjustAspectRatio()
        {
            if (Project == null) return;
         
            Camera c = Project.CurrentLevel.GetCamera();
            c.Viewport = _graphics.GraphicsDevice.Viewport;
            c.Update(c.Position, _graphics.GraphicsDevice.Viewport.AspectRatio);
        }

        //In this class, the contents are not managed or edited here, it will only manage the very project
    }
}
