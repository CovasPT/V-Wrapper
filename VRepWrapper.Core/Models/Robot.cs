using System.Collections.Generic;
namespace VRepWrapper.Core.Models
{
    public class Robot
    {
        public string Name { get; }
        public string IpAddress { get; }
        public int Port { get; }

        public List<Joint> Joints { get; } = new List<Joint>();

        public Robot(string name, string ipAddress, int port)
        {
            Name = name;
            IpAddress = ipAddress;
            Port = port;
        }

        public void AddJoint(Joint joint)
        {
            Joints.Add(joint);
        }
    }
}