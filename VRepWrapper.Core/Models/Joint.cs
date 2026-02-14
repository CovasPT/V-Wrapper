namespace VRepWrapper.Core.Models
{
    public class Joint
    {
        public string Name { get;}
        public int Handle { get; private set; }
        public float Position { get; private set; }

        public Joint(string name)
        {
            Name = name;
            Handle = -1;
        }
        public void UpdatePosition(float newPosition)
        {
            Position = newPosition;
        }
        public void SetHandle(int handle)
        {
            Handle = handle;
        }
    }
}