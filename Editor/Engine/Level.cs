using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Editor.Engine.Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System.Windows.Forms;

namespace Editor.Engine
{
    internal class Level : ISerializable //RESPONSIBLE FOR INITIALIZING THE CONTENTS OF THE LEVEL
    {
        //accessors
        public Camera GetCamera() { return m_camera; } //Level has its camera

        //members
        private List<Models> m_models = new(); //level has its list of models
        private Camera m_camera = new(new Vector3(0, 0, -20), 16 / 9);

        private bool m_selectionUpdated = false;


        public Level() { }

        public bool SelectionUpdated
        {
            get { return m_selectionUpdated; }
            set { m_selectionUpdated = value; }
        }

        public void LoadContent(ContentManager _content) //load the content models into the level
        {
            //Models teapot = new(_content.Load<Model>("Teapot"), _content.Load<Texture>("Metal"), Vector3.Zero, 1.0f);
            Models teapot = new(_content, "Teapot", "Metal", "MyShader", new Vector3(0, 0, 0), 15.0f);
            //teapot.SetShader(_content.Load<Effect>("MyShader"));
            AddModel(teapot);

            /*teapot = new(_content, "Teapot", "Metal", "MyShader", new Vector3(1, 0, 0), 1.0f);
            AddModel(teapot);*/
        }

        public void HandleTranslate()
        {
            InputController ic = InputController.Instance;
            Vector3 translate = Vector3.Zero;

            if (ic.IsKeyDown(Keys.Left)) translate.X += -10; //if key pressed is left
            if (ic.IsKeyDown(Keys.Right)) translate.X += 10; //if right is pressed
            if (ic.IsKeyDown(Keys.Menu)) //alt key
            {
                if (ic.IsKeyDown(Keys.Up)) translate.Z += 1;
                if (ic.IsKeyDown(Keys.Down)) translate.Z += -1;
            }
            else
            {
                if (ic.IsKeyDown(Keys.Up)) translate.Y += 10;
                if (ic.IsKeyDown(Keys.Down)) translate.Y += -10;
            }
            if (ic.IsButtonDown(MouseButtons.Middle))
            {
                Vector2 dir = ic.MousePosition - ic.LastPosition;
                translate.X =- dir.X;
                translate.Y = dir.Y;
            }
            if (ic.GetWheel() != 0)
            {
                translate.Z = ic.GetWheel() * 2;
            }
            if (translate != Vector3.Zero)
            {
                bool modelTranslated = false;
                foreach(Models model in m_models)
                {
                    if (model.Selected)
                    {
                        modelTranslated = true;
                        model.Translate(translate / 1000, m_camera);
                    }
                }
                if (!modelTranslated)
                {
                    m_camera.Translate(translate * 0.001f);
                }
               
            }

        }

        private void HandleRotate(float _delta)
        {
            InputController ic = InputController.Instance;
            if ((ic.IsButtonDown(MouseButtons.Right)) && (!ic.IsKeyDown(Keys.Menu)))
            {
                Vector2 dir = ic.MousePosition - ic.LastPosition;
                if (dir != Vector2.Zero)
                {
                    Vector3 movement = new Vector3(dir.Y, dir.X, 0) * _delta;
                    bool modelRotated = false;
                    foreach (Models model in m_models)
                    {
                        if (model.Selected)
                        {
                            modelRotated = true;
                            model.Rotation += movement;
                        }
                    }
                    if (!modelRotated)
                    {
                        m_camera.Rotate(movement);
                    }
                    
                }
            }
        }

        private void HandleScale(float _delta)
        {
            InputController ic = InputController.Instance;
            if ((ic.IsButtonDown(MouseButtons.Right)) && (ic.IsKeyDown(Keys.Menu)))
            {
                float l = ic.MousePosition.X - ic.LastPosition.X;
                if (l != 0)
                {
                    l *= _delta;
                    foreach(Models model in m_models)
                    {
                        if (model.Selected)
                        {
                            model.Scale += 1;
                        }
                    }
                }
            }
        }

        private void HandlePick()
        {
            InputController ic = InputController.Instance;
            if (ic.IsButtonDown(MouseButtons.Left))
            {
                bool selected = false; //set selected as false
                bool changed = false; //set if selection state is changed

                Ray r = ic.GetPickRay(m_camera);
                foreach (Models model in m_models)
                {
                    bool prevSelected = model.Selected;
                    model.Selected = false;

                    foreach(ModelMesh mesh in model.Mesh.Meshes) //checks if there is collission when clicking
                    {
                        BoundingSphere s = mesh.BoundingSphere;
                        s = s.Transform(model.GetTransform());
                        float? f = r.Intersects(s); //checks if float has value or ray has interesected with smth
                        if (f.HasValue)
                        {
                            model.Selected = true;
                            selected = true;
                        }
                    }

                    if (prevSelected != model.Selected) //if the selection status is changed (previous selection is not the same as current)
                    {
                        changed = true;
                    }
                }

                if (changed) //only when the model is selected and changed does it turn true
                {
                    m_selectionUpdated = true; //tells the proprty to update
                }

            }
        }

        public void Update(float _delta)
        {
            HandleTranslate();  
            HandleRotate(_delta);
            HandleScale(_delta);
            HandlePick();
        }

        public void AddModel(Models _model) //add model method
        {
            m_models.Add(_model);
        }

        public List<Models> GetSelectedModels() //gives list of selected models
        {
            List<Models> models = new List<Models>();
            foreach(var model in m_models)
            {
                if (model.Selected) models.Add(model);
            }
            return models;
        }

        public void Render() //render method
        {
            foreach (Models m in m_models) //for each models
            {
                m.Render(m_camera.View, m_camera.Projection);
            }
        }

        public void Serialize(BinaryWriter _stream) //save method
        {
            _stream.Write(m_models.Count);
            foreach (var model in m_models)
            {
                model.Serialize(_stream);
            }
            m_camera.Serialize(_stream);
        }

        public void Deserialize(BinaryReader _stream, ContentManager _content) //load method
        {
            int modelCount = _stream.ReadInt32();
            for (int count = 0; count < modelCount; count++) 
            {
                Models m = new();
                m.Deserialize(_stream, _content);
                m_models.Add(m);
            }
            m_camera.Deserialize(_stream, _content);
        }

        public override string ToString()
        {
            string s = string.Empty;
            foreach(Models m in m_models)
            {
                if (m.Selected)
                {
                    s += "\nModel: Pos: " + m.Position.ToString() +
                        " Rot: " + m.Rotation.ToString();
                }
            }

           return m_camera.ToString() + s;
        }
    }

}
