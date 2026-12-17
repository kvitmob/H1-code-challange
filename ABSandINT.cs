abstract class Animal
{
    // >>> АКЦЕНТ 1: Общее свойство в базовом классе.
    // Не нужно писать Name отдельно в Cat и Dog — оба получают его автоматически.
    public string Name { get; set; }

    // >>> АКЦЕНТ 2: Готовый метод с телом внутри abstract-класса.
    // Общая логика сна лежит в одном месте, а не копируется в каждый класс.
    public void Sleep()
    {
        Console.WriteLine(Name + " sleeps");
    }

    // >>> АКЦЕНТ 3: Обязательный шаблон без тела.
    // База говорит "звук должен быть", но как именно — решает каждый наследник через override.
    public abstract void MakeSound();
}

class Cat : Animal
{
    // >>> АКЦЕНТ 4: Слово override.
    // Показываем, что мы переопределяем абстрактный метод родителя Animal.
    public override void MakeSound()
    {
        Console.WriteLine(Name + " says Meow");
    }
}

class Dog : Animal
{
    // >>> АКЦЕНТ 4 (продолжение): Другой наследник — свой override со своей логикой.
    public override void MakeSound()
    {
        Console.WriteLine(Name + " says Woof");
    }
}

class Program
{
    static void Main()
    {
        // >>> АКЦЕНТ 5: Список хранит общий базовый тип Animal.
        // Сюда попадут только наследники Animal — случайный RobotVacuum сюда не пройдёт.
        List<Animal> animals = new List<Animal>();
        animals.Add(new Cat { Name = "Misse" });
        animals.Add(new Dog { Name = "Rex" });

        foreach (Animal a in animals)
        {
            a.Sleep();     // Берём готовый общий метод из базы.
            a.MakeSound(); // Вызываем нужный override в зависимости от реального объекта.
        }
    }
}














// >>> АКЦЕНТ 1: Это не базовый класс, а контракт ("умение издавать звук").
// Здесь нет общих полей состояния и готовых методов как в примере с Animal.
interface ISound
{
    void MakeSound();
}

class Cat : ISound
{
    // >>> АКЦЕНТ 2: Реализация интерфейса без слова override.
    // Просто обычный public-метод, который закрывает требование контракта ISound.
    public void MakeSound()
    {
        Console.WriteLine("Cat: Meow");
    }
}

// >>> АКЦЕНТ 3: Совсем другой класс, не связанный с Cat по смыслу.
// RobotVacuum — не животное, но контракт ISound выполнить может.
class RobotVacuum : ISound
{
    // >>> АКЦЕНТ 3 (продолжение): Своя реализация того же контракта.
    public void MakeSound()
    {
        Console.WriteLine("Robot: Beep");
    }
}

class Program
{
    static void Main()
    {
        // >>> АКЦЕНТ 4: Список объединяет разные по природе объекты по общему умению.
        // В одном List<ISound> спокойно лежат и Cat, и RobotVacuum.
        List<ISound> noisyThings = new List<ISound>();
        noisyThings.Add(new Cat());
        noisyThings.Add(new RobotVacuum());

        foreach (ISound thing in noisyThings)
        {
            // Вызываем метод по контракту ISound без проверки, кто это: кот или пылесос.
            thing.MakeSound();
        }
    }
}