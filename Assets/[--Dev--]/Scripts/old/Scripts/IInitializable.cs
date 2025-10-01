// /*
// Created by Darsan
// */
public interface IInitializable
{
    bool Initialized { get; }
    void Init();
}

public interface IInitializable<in T>
{
    bool Sleek_Initialized { get; }
    void Sleek_Init(T item);
}