// /*
// Created by Darsan
// */
public interface Sleek_IInitializable
{
    bool Sleek_Initialized { get; }
    void Init();
}

public interface Sleek_IInitializable<in T>
{
    bool Sleek_Initialized { get; }
    void Sleek_Init(T item);
}