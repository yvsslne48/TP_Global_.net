namespace Video_1.Services
{
    //les interface f .net kaybdaw b I <-- i
    public interface ISessionManagerService
    {
        public void add(string key, object obj, HttpContext context);
        public T Get<T>(string key, HttpContext context);

    }
}
