public class UserRepository
{
    private readonly List<User> _users = new();
    private int _nextId = 1;

    public List<User> GetAll() => _users;

    public User? GetById(int id) =>
        _users.FirstOrDefault(u => u.Id == id);

    public User Add(User user)
    {
        user.Id = _nextId++;
        _users.Add(user);
        return user;
    }

    public User? Update(int id, User updated)
    {
        var user = GetById(id);
        if (user is null) return null;

        user.Name = updated.Name;
        user.Email = updated.Email;
        return user;
    }

    public bool Delete(int id)
    {
        var user = GetById(id);
        if (user is null) return false;

        _users.Remove(user);
        return true;
    }
}
