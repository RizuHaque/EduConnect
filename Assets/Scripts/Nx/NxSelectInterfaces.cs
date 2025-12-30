namespace Home
{
    public interface INxSelectable
    {
        void Select();
        void Deselect();
    }
    public interface INxSelector
    {
        void Select(int id);
    }
}