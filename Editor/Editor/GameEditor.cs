using System.Windows.Forms;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Editor.Editor
{
    public class GameEditor : Game
    {
        internal Project Project { get; set; } //remove level line, add project

        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        private FormEditor m_parent; //reference to the windows form

        //private Level m_level;


       /* private Camera m_camera;
        private Models m_teapot;
        private Effect m_myShader;
        private Texture m_metalTexture;*/

        public GameEditor() //base constructor
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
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
            //add a camera
            //m_camera = new Camera(new Vector3(0, 1, 1), _graphics.GraphicsDevice.Viewport.AspectRatio);
            RasterizerState state = new RasterizerState();
            state.CullMode = CullMode.None;
            GraphicsDevice.RasterizerState = state;

            base.Initialize();
        }

        protected override void LoadContent()
        {
            //_spriteBatch = new SpriteBatch(GraphicsDevice);

            /*m_myShader = Content.Load<Effect>("MyShader");
            m_metalTexture = Content.Load<Texture>("Metal");
            m_teapot = new Models(Content.Load<Model>("Teapot"), m_metalTexture, Vector3.Zero, 1);
            m_teapot.SetShader(m_myShader);*/

            /*m_level = new();
            m_level.LoadContent(Content);
            AdjustAspectRatio();*/

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            //m_teapot.Render(m_camera.View, m_camera.Projection);

            //m_level.Render();

            if (Project != null) Project.Render();

            base.Draw(gameTime);
        }

        public void AdjustAspectRatio()
        {
            if (Project == null) return;
         
            Camera c = Project.CurrentLevel.GetCamera();
            c.Update(c.Position, _graphics.GraphicsDevice.Viewport.AspectRatio);
        }
    }
}
