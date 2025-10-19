using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
//using System.Runtime.Serialization;
using Editor.Engine.Interfaces;

//using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

using System.ComponentModel;

namespace Editor.Engine
{
    internal class Models : ISerializable, INotifyPropertyChanged//RESPONSIBLE FOR THE OBJECT CREATION IN THE LEVEL
    {


        //accessors
        [Browsable(false)]
        public Model Mesh { get; set; } //model
        [Browsable(false)]
        public Effect Shader { get; set; } //shader
        [Category("Transformation")]
        [Description("Position of the model in world space")]
        public Vector3 Position { get => m_position; 
            set {
                if (m_position != value)
                {
                    m_position = value;
                    OnPropertyChanged(nameof(Position));
                }
            } 
        }

        [Category("Transformation")]
        [Description("Rotation of the model")]
        public Vector3 Rotation { get => m_rotation; 
            set {
                if (m_rotation != value)
                {
                    m_rotation = value;
                    OnPropertyChanged(nameof(Rotation));
                }                
            } 
        }

        [Category("Transformation")]
        [Description("Scale of the model")]
        public float Scale { get => m_scale;
            set {
                if (m_scale != value)
                {
                    m_scale = value;
                    OnPropertyChanged(nameof(Scale));
                }
            }
        } //size

        [Category("State")]
        [Description("Selection status")]
        public bool Selected {get; set; } = false;

        //texturing
        [Browsable(false)]
        public Texture Texture { get; set; } //texture

        //members
        private Vector3 m_position;
        private Vector3 m_rotation;
        private float m_scale;
        private string m_diffuseTexture;
        private ContentManager m_contentManager;

        [Category("Appearance")]
        [Description("Diffuse texture of the model")]
        [TypeConverter(typeof(DiffuseTextureConverter))]
        public string DiffuseTexture
        {
            get => m_diffuseTexture;
            set
            {
                if (m_diffuseTexture != value)
                {
                    m_diffuseTexture = value;
                    OnPropertyChanged(nameof(DiffuseTexture));
                    UpdateTexture();
                }
            }
        }
        
 
        public Models() { }

        public Models(ContentManager _content, string _model, string _texture, string _effect, Vector3 _position, float _scale)
        {
            //create model
           Create(_content, _model, _texture, _effect, _position, _scale);
        }

        public void SetShader(Effect _effect) //set shader
        {
            Shader = _effect;
            foreach(ModelMesh mesh in Mesh.Meshes)
            {
                foreach(ModelMeshPart meshPart in mesh.MeshParts)
                {
                    meshPart.Effect = Shader;
                }
            }
        }

        //create model
        public void Create(ContentManager _content, string _model, string _texture, string _effect, Vector3 _position, float _scale)
        {
            m_contentManager = _content;
            Mesh = _content.Load<Model>(_model);
            Mesh.Tag = _model;
            Texture = _content.Load<Texture>(_texture);
            Texture.Tag = _texture;
            Shader = _content.Load<Effect>(_effect);
            Shader.Tag = _effect;
            SetShader(Shader);
            m_position = _position;
            Scale = _scale;

            DiffuseTexture = _texture;
        }

        private void UpdateTexture()
        {
            if (string.IsNullOrEmpty(DiffuseTexture)) return;

            string textureName = DiffuseTexture switch
            {
                "Grass" => "Grass",
                "HeightMap" => "HeightMap",
                "Metal" => "Metal",
                _ => "Grass"
            };

            try
            {
                Texture = m_contentManager.Load<Texture>(textureName);
                Texture.Tag = textureName;
            }
            catch {
                Console.WriteLine($"Could not load texture {textureName}");
            }
        }

        public void Translate(Vector3 _translate, Camera _camera)
        {
            float distance = Vector3.Distance(_camera.Target, _camera.Position);
            Vector3 forward = _camera.Target - _camera.Position;
            forward.Normalize();
            Vector3 left = Vector3.Cross(forward, Vector3.Up);
            left.Normalize();
            Vector3 up = Vector3.Cross(left, forward);
            up.Normalize();
            Position += left * _translate.X * distance;
            Position += up * _translate.Y * distance;
            Position += forward * _translate.Z * 100f;
        }

        public void Rotate(Vector3 _rotate)
        {
            Rotation += _rotate;
        }

        //get behaviour of model
        public Matrix GetTransform()
        {
            return Matrix.CreateScale(Scale) * Matrix.CreateFromYawPitchRoll(Rotation.Y, Rotation.X, Rotation.Z) * Matrix.CreateTranslation(Position);
        }

        public void Render(Matrix _view, Matrix _projection) //render method
        {
           /* m_position.X += 0.001f;
            m_rotation.Y += 0.005f;*/

            Shader.Parameters["World"].SetValue(GetTransform());
            Shader.Parameters["WorldViewProjection"].SetValue(GetTransform() * _view *  _projection);
            Shader.Parameters["Texture"].SetValue(Texture);
            Shader.Parameters["Tint"].SetValue(Selected);

            foreach (ModelMesh mesh in Mesh.Meshes)
            {
                mesh.Draw();
            }
        }

        public void Serialize(BinaryWriter _stream) //save method
        {
            _stream.Write(Mesh.Tag.ToString());
            _stream.Write(Texture.Tag.ToString());
            _stream.Write(Shader.Tag.ToString());

            HelpSerialize.Vec3(_stream, Position);
            HelpSerialize.Vec3(_stream, Rotation);

            _stream.Write(Scale);
        }

        public void Deserialize(BinaryReader _stream, ContentManager _content) //load method
        { 
            string mesh = _stream.ReadString();
            string texture = _stream.ReadString();  
            string shader = _stream.ReadString();

            Position = HelpDeserialize.Vec3(_stream);
            Rotation = HelpDeserialize.Vec3(_stream);

            Scale = _stream.ReadSingle();
            Create(_content, mesh, texture, shader, Position, Scale);
            DiffuseTexture = texture;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public class DiffuseTextureConverter : StringConverter
        {
            public override bool GetStandardValuesSupported(ITypeDescriptorContext context) => true;
            public override bool GetStandardValuesExclusive(ITypeDescriptorContext context) => true;

            public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
            {
                return new StandardValuesCollection(new List<string> {"Grass", "HeightMap", "Metal" });
            }
           
        }
    }
}
