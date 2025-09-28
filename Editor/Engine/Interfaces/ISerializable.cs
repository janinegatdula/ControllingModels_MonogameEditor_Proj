using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework.Content;

namespace Editor.Engine.Interfaces
{
    internal interface ISerializable //RESPONSIBLE FOR EASY DEFAULT METHODS FOR CLASSES THAT NEEDS SAVING/LOADING
    {
        public void Serialize(BinaryWriter _stream); //SAVE METHOD
        public void Deserialize(BinaryReader _stream, ContentManager _content); //LOAD METHOD
    }
}
