namespace VRepWrapper.Core.Models
{
    public class Joint
    {
        public string Name { get; }
        public int Handle { get; }
        public float Position { get; private set; }

        public Joint(string name, int handle, float initialPosition = 0)
        {
            Name = name;
            Handle = handle;
            Position = initialPosition;
        }
        public void UpdatePosition(float newPosition)
        {
            Position = newPosition;
        }
    }
}