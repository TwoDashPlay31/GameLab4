namespace GameData
{
    // Интерфейс "сохранятеля": любой класс, который умеет сохранить и загрузить
    // данные типа T. Код, который сохраняет, работает только через этот интерфейс
    // и не знает, JSON там внутри, XML или что-то ещё.
    public interface ISaveList<T>
    {
        T Load(string path);
        void Save(T data, string path);
    }
}
