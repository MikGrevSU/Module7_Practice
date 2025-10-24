// Программа демонстрирует работу трех паттернов проектирования: Команда, Шаблонный метод и Посредник.
// 1. Паттерн Команда — управление устройствами умного дома, включая отмену, повтор и макрокоманды.
// 2. Паттерн Шаблонный метод — генерация отчетов различных форматов (PDF, Excel, HTML, CSV).
// 3. Паттерн Посредник — чат-система с несколькими каналами и поддержкой приватных сообщений.

using System;
using System.Collections.Generic;

public interface ICommand
{
    void Execute();
    void Undo();
}

public class Light
{
    public void On() { Console.WriteLine("Свет включен"); }
    public void Off() { Console.WriteLine("Свет выключен"); }
}

public class AirConditioner
{
    public void On() { Console.WriteLine("Кондиционер включен"); }
    public void Off() { Console.WriteLine("Кондиционер выключен"); }
}

public class Television
{
    public void On() { Console.WriteLine("Телевизор включен"); }
    public void Off() { Console.WriteLine("Телевизор выключен"); }
}

public class Curtains
{
    public void Open() { Console.WriteLine("Шторы открыты"); }
    public void Close() { Console.WriteLine("Шторы закрыты"); }
}

public class MusicPlayer
{
    public void Play() { Console.WriteLine("Музыка играет"); }
    public void Stop() { Console.WriteLine("Музыка остановлена"); }
}

public class CommandOn : ICommand
{
    private Action executeAction;
    private Action undoAction;
    public CommandOn(Action exec, Action undo) { executeAction = exec; undoAction = undo; }
    public void Execute() { executeAction(); }
    public void Undo() { undoAction(); }
}

public class MacroCommand : ICommand
{
    private List<ICommand> commands;
    public MacroCommand(List<ICommand> cmds) { commands = cmds; }
    public void Execute() { foreach (var c in commands) c.Execute(); }
    public void Undo() { for (int i = commands.Count - 1; i >= 0; i--) commands[i].Undo(); }
}

public class RemoteControl
{
    private Dictionary<int, (ICommand on, ICommand off)> slots = new Dictionary<int, (ICommand, ICommand)>();
    private Stack<ICommand> history = new Stack<ICommand>();
    private Stack<ICommand> redoStack = new Stack<ICommand>();

    public void SetSlot(int slot, ICommand on, ICommand off)
    {
        slots[slot] = (on, off);
    }

    public void PressOn(int slot)
    {
        if (slots.ContainsKey(slot))
        {
            slots[slot].on.Execute();
            history.Push(slots[slot].on);
            redoStack.Clear();
        }
        else Console.WriteLine("Слот не назначен");
    }

    public void PressOff(int slot)
    {
        if (slots.ContainsKey(slot))
        {
            slots[slot].off.Execute();
            history.Push(slots[slot].off);
            redoStack.Clear();
        }
        else Console.WriteLine("Слот не назначен");
    }

    public void Undo()
    {
        if (history.Count > 0)
        {
            var cmd = history.Pop();
            cmd.Undo();
            redoStack.Push(cmd);
        }
        else Console.WriteLine("Нет команд для отмены");
    }

    public void Redo()
    {
        if (redoStack.Count > 0)
        {
            var cmd = redoStack.Pop();
            cmd.Execute();
            history.Push(cmd);
        }
        else Console.WriteLine("Нет команд для повтора");
    }
}

public abstract class ReportGenerator
{
    public void GenerateReport()
    {
        LoadData();
        FormatData();
        GenerateHeader();
        GenerateContent();
        if (CustomerWantsSave()) SaveReport();
        Hook();
    }

    protected abstract void LoadData();
    protected abstract void FormatData();
    protected abstract void GenerateHeader();
    protected abstract void GenerateContent();
    protected abstract void SaveReport();
    protected virtual bool CustomerWantsSave() { return true; }
    protected virtual void Hook() { }
}

public class PdfReport : ReportGenerator
{
    protected override void LoadData() { Console.WriteLine("Загрузка данных для PDF"); }
    protected override void FormatData() { Console.WriteLine("Форматирование данных для PDF"); }
    protected override void GenerateHeader() { Console.WriteLine("Создание заголовка PDF"); }
    protected override void GenerateContent() { Console.WriteLine("Создание содержимого PDF"); }
    protected override void SaveReport() { Console.WriteLine("Сохранение PDF файла"); }
}

public class ExcelReport : ReportGenerator
{
    protected override void LoadData() { Console.WriteLine("Загрузка данных для Excel"); }
    protected override void FormatData() { Console.WriteLine("Форматирование данных для Excel"); }
    protected override void GenerateHeader() { Console.WriteLine("Создание заголовка Excel"); }
    protected override void GenerateContent() { Console.WriteLine("Создание таблиц Excel"); }
    protected override void SaveReport() { Console.WriteLine("Сохранение Excel файла"); }
}

public class HtmlReport : ReportGenerator
{
    protected override void LoadData() { Console.WriteLine("Загрузка данных для HTML"); }
    protected override void FormatData() { Console.WriteLine("Форматирование данных для HTML"); }
    protected override void GenerateHeader() { Console.WriteLine("Создание заголовка HTML"); }
    protected override void GenerateContent() { Console.WriteLine("Создание HTML контента"); }
    protected override void SaveReport() { Console.WriteLine("Сохранение HTML файла"); }
}

public class CsvReport : ReportGenerator
{
    protected override void LoadData() { Console.WriteLine("Загрузка данных для CSV"); }
    protected override void FormatData() { Console.WriteLine("Форматирование данных для CSV"); }
    protected override void GenerateHeader() { Console.WriteLine("Создание заголовка CSV"); }
    protected override void GenerateContent() { Console.WriteLine("Создание строк CSV"); }
    protected override void SaveReport() { Console.WriteLine("Сохранение CSV файла"); }
}

public interface IMediator
{
    void Send(string message, IUser sender, string channel);
    void Register(IUser user, string channel);
    void PrivateMessage(IUser from, IUser to, string message);
}

public interface IUser
{
    string Name { get; }
    void Receive(string message, string from);
}

public class ChannelMediator : IMediator
{
    private Dictionary<string, List<IUser>> channels = new Dictionary<string, List<IUser>>();
    public void Register(IUser user, string channel)
    {
        if (!channels.ContainsKey(channel)) channels[channel] = new List<IUser>();
        channels[channel].Add(user);
        Broadcast($"{user.Name} вошел в канал {channel}", user, channel);
    }

    public void Send(string message, IUser sender, string channel)
    {
        if (!channels.ContainsKey(channel))
        {
            Console.WriteLine("Канал не существует");
            return;
        }
        foreach (var u in channels[channel])
        {
            if (u != sender) u.Receive(message, sender.Name);
        }
    }

    public void PrivateMessage(IUser from, IUser to, string message)
    {
        Console.WriteLine($"(Приват) {from.Name} -> {to.Name}: {message}");
    }

    private void Broadcast(string msg, IUser sender, string channel)
    {
        foreach (var u in channels[channel])
        {
            if (u != sender) u.Receive(msg, "Система");
        }
    }
}

public class User : IUser
{
    public string Name { get; private set; }
    private IMediator mediator;
    private string channel;
    public User(string name, IMediator med, string ch)
    {
        Name = name;
        mediator = med;
        channel = ch;
        mediator.Register(this, ch);
    }
    public void Send(string msg)
    {
        Console.WriteLine($"{Name} отправил: {msg}");
        mediator.Send(msg, this, channel);
    }
    public void PrivateTo(IUser user, string msg)
    {
        mediator.PrivateMessage(this, user, msg);
    }
    public void Receive(string msg, string from)
    {
        Console.WriteLine($"{Name} получил от {from}: {msg}");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Паттерн Команда ===");
        Light l = new Light();
        Television t = new Television();
        AirConditioner a = new AirConditioner();
        Curtains c = new Curtains();
        MusicPlayer m = new MusicPlayer();
        RemoteControl r = new RemoteControl();

        ICommand lightOn = new CommandOn(l.On, l.Off);
        ICommand lightOff = new CommandOn(l.Off, l.On);
        ICommand tvOn = new CommandOn(t.On, t.Off);
        ICommand tvOff = new CommandOn(t.Off, t.On);
        ICommand acOn = new CommandOn(a.On, a.Off);
        ICommand acOff = new CommandOn(a.Off, a.On);
        ICommand curtainsOpen = new CommandOn(c.Open, c.Close);
        ICommand curtainsClose = new CommandOn(c.Close, c.Open);
        ICommand musicPlay = new CommandOn(m.Play, m.Stop);
        ICommand musicStop = new CommandOn(m.Stop, m.Play);

        r.SetSlot(1, lightOn, lightOff);
        r.SetSlot(2, tvOn, tvOff);
        r.SetSlot(3, acOn, acOff);
        r.SetSlot(4, curtainsOpen, curtainsClose);
        r.SetSlot(5, musicPlay, musicStop);

        r.PressOn(1);
        r.PressOff(1);
        r.Undo();
        r.Redo();

        List<ICommand> macroCmds = new List<ICommand> { lightOn, tvOn, musicPlay };
        ICommand macro = new MacroCommand(macroCmds);
        r.SetSlot(6, macro, macro);
        Console.WriteLine("Выполнение макрокоманды:");
        r.PressOn(6);
        Console.WriteLine("Отмена макрокоманды:");
        r.Undo();

        Console.WriteLine("\n=== Паттерн Шаблонный метод ===");
        ReportGenerator pdf = new PdfReport();
        ReportGenerator excel = new ExcelReport();
        ReportGenerator html = new HtmlReport();
        ReportGenerator csv = new CsvReport();
        pdf.GenerateReport();
        excel.GenerateReport();
        html.GenerateReport();
        csv.GenerateReport();

        Console.WriteLine("\n=== Паттерн Посредник ===");
        ChannelMediator chat = new ChannelMediator();
        User u1 = new User("Алиса", chat, "Общий");
        User u2 = new User("Боб", chat, "Общий");
        User u3 = new User("Чарли", chat, "Игры");
        u1.Send("Привет всем!");
        u2.Send("Привет, Алиса!");
        u1.PrivateTo(u2, "Как дела?");
        u3.Send("Кто хочет поиграть?");
    }
}

/*

Паттерн Команда:
1. Преимущества — гибкость, возможность отмены и повтора действий, добавление новых устройств без изменения старого кода.
2. Расширение — добавлением новых классов команд и устройств.
3. Макрокоманды позволяют выполнять несколько действий одной кнопкой.

Паттерн Шаблонный метод:
1. Преимущества — общий алгоритм и возможность изменять отдельные шаги.
2. Расширение — добавлением новых классов отчетов, не изменяя базовый шаблон.
3. Абстрактные методы — шаги алгоритма, hook — дополнительные действия.

Паттерн Посредник:
1. Преимущества — уменьшение связей между объектами, управление взаимодействием через один центр.
2. Расширение — добавление каналов, приватных сообщений, блокировки пользователей.
3. Абстрактные методы — Send, Register; hook — уведомления, проверки.
*/

// === Паттерн Команда ===
// Свет включен
// Свет выключен
// Свет включен
// Свет выключен
// Выполнение макрокоманды:
// Свет включен
// Телевизор включен
// Музыка играет
// Отмена макрокоманды:
// Музыка остановлена
// Телевизор выключен
// Свет выключен

// === Паттерн Шаблонный метод ===
// Загрузка данных для PDF
// Форматирование данных для PDF
// Создание заголовка PDF
// Создание содержимого PDF
// Сохранение PDF файла
// Загрузка данных для Excel
// Форматирование данных для Excel
// Создание заголовка Excel
// Создание таблиц Excel
// Сохранение Excel файла
// Загрузка данных для HTML
// Форматирование данных для HTML
// Создание заголовка HTML
// Создание HTML контента
// Сохранение HTML файла
// Загрузка данных для CSV
// Форматирование данных для CSV
// Создание заголовка CSV
// Создание строк CSV
// Сохранение CSV файла

// === Паттерн Посредник ===
// Алиса получил от Система: Боб вошел в канал Общий
// Алиса отправил: Привет всем!
// Боб получил от Алиса: Привет всем!
// Боб отправил: Привет, Алиса!
// Алиса получил от Боб: Привет, Алиса!
// (Приват) Алиса -> Боб: Как дела?
// Чарли отправил: Кто хочет поиграть?
// PS C:\Users\User\Desktop\c#\CsLab> 