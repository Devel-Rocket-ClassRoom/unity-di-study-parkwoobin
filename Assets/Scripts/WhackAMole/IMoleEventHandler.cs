namespace DIStudy.WhackAMole.Student
{
    public interface IMoleEventHandler
    {
        void OnMoleHit(Mole mole);
        void OnMoleHidden(Mole mole);
    }
}
