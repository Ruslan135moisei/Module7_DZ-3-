using System;
using System.Collections.Generic;
namespace MediatorDemo
{
    interface IMediator
    {
        void Register(User u);
        void Unregister(User u);
        void Send(string from, string to, string message);
    }
    class ChatRoom : IMediator
    {
        private Dictionary<string, User> users = new Dictionary<string, User>();
        public void Register(User u)
        {
            if (!users.ContainsKey(u.Name))
            {
                users[u.Name] = u;
                u.SetMediator(this);
                BroadcastSystemMessage($"{u.Name} присоединился к чату.");
            }
            else Console.WriteLine("Пользователь с таким именем уже существует.");
        }
        public void Unregister(User u)
        {
            if (users.Remove(u.Name)) BroadcastSystemMessage($"{u.Name} покинул чат.");
            else Console.WriteLine("Пользователь не найден в чате.");
        }
        public void Send(string from, string to, string message)
        {
            if (!users.ContainsKey(from))
            {
                Console.WriteLine("Отправитель не подключён к чату.");
                return;
            }

            if (string.IsNullOrEmpty(to))
            {
                foreach (var kv in users)
                {
                    if (kv.Key != from) kv.Value.Receive(from, message);
                }
                return;
            }

            if (users.ContainsKey(to)) users[to].Receive(from, message);
            else Console.WriteLine("Получатель не найден.");
        }
        private void BroadcastSystemMessage(string msg)
        {
            foreach (var kv in users) kv.Value.Receive("Система", msg);
        }
    }
    class User
    {
        public string Name { get; private set; }
        private IMediator mediator;
        public User(string name) => Name = name;
        public void SetMediator(IMediator m) => mediator = m;
        public void Send(string to, string message)
        {
            if (mediator == null)
            {
                Console.WriteLine("Пользователь не подключён к чату.");
                return;
            }
            mediator.Send(Name, to, message);
        }
        public void Receive(string from, string message) =>
            Console.WriteLine($"[{Name}] {from}: {message}");
    }
    class Program
    {
        static void Main(string[] args)
        {
            var room = new ChatRoom();
            var alice = new User("Алиса");
            var bob = new User("Боб");
            var charlie = new User("Чарли");
            room.Register(alice);
            room.Register(bob);
            alice.Send("", "Всем привет!");
            bob.Send("Алиса", "Привет, Алиса!");
            room.Register(charlie);
            charlie.Send("", "Привет всем, я новенький!");
            room.Unregister(bob);
            bob.Send("", "Я всё ещё здесь?");
        }
    }
}