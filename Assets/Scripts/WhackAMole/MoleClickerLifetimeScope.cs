using VContainer;
using VContainer.Unity;
using DIStudy.WhackAMole.Student;
using UnityEngine;

public class MoleClickerLifetimeScope : LifetimeScope
{
    [SerializeField]
    private MyGameConfig m_Config = new MyGameConfig();
    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterInstance(m_Config);
        builder.Register<IScoreService, MyScoreService>(Lifetime.Singleton);
        builder.Register<ISaveService, MyPlayerPrefsSaveService>(Lifetime.Singleton);

        builder.RegisterComponentInHierarchy<MyAudioManager>().As<IAudioService>();
        builder.RegisterComponentInHierarchy<MyGameHudController>();
        builder.RegisterEntryPoint<MoleSpawner>().As<IMoleEventHandler>();
        builder.RegisterEntryPoint<MyGameDirector>().AsSelf().As<IGameStateService>();
    }
}
