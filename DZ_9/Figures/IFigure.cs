

namespace DZ_9
{
    public interface IFigure
    {
        void MoveHorizontal(int dx);
        void MoveVertical(int dy);
        void ChangeColor(string newColor);
        bool CheckVisibility();
        void Print();
    }
}
