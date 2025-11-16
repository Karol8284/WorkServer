namespace WorkServer.Models
{
    public class Project
    {
        public int _Id { get; set; }
        public string _Name { get; set; }
        public string _Description { get; set; }
        public string _Author { get; set; }
        public string _Directory { get; set; }
        public List<User> _UserList { get; set; }
        public List<UserPermisions> _UserPermisionList { get; set; }
        public string _Version { get; set; }
        List<FileEntry> _Files { get; set; }
        public DateTime _CreatedAt { get; set; }
        //public ProjectChangeHistory UpdatesHistory { get; set; }


        public Project() { }

        public Project(int id, string name, string description, string author, string projectDiretory,List<User> usersList, List<UserPermisions> userPermisionList, string version) 
        {
            _Id = id;
            _Name = name;
            _Description = description;
            _Author = author;
            _Directory = projectDiretory;
            _UserList = usersList;
            _UserPermisionList = userPermisionList;
            _Version = version;


            _CreatedAt = DateTime.Now;




            //UpdatesHistory +=  new ProjectChangeHistory()
            //{
            //    UpdatedAt = _CreatedAt,
            //    UpdatedBy = _Author,
            //    UpdateDescription = "Project created"
            //};
        }

        public void CreateNew()
        {

        }
        public bool TryAddUser(User user, UserPermisions userPermisions)
        {
            if (_UserList == null)
            {
                _UserList = new List<User>();
            }
            if (_UserPermisionList == null)
            {
                _UserPermisionList = new List<UserPermisions>();
            }
            if (!_UserList.Any(u => u.Id == user.Id))
            {
                _UserList.Add(user);
                _UserPermisionList.Add(userPermisions);
                return true;
            }
            return false;
        }
        public bool TryRemoveUser(string userId)
        {
            if (_UserList == null || _UserPermisionList == null)
            {
                return false;
            }
            var user = _UserList.FirstOrDefault(u => u.Id == userId);
            if (user != null)
            {
                int index = _UserList.IndexOf(user);
                _UserList.RemoveAt(index);
                _UserPermisionList.RemoveAt(index);
                return true;
            }
            return false;
        }
        public bool TryChangeUserPermisions(string userId, UserPermisions newPermisions)
        {
            if (_UserList == null || _UserPermisionList == null)
            {
                return false;
            }
            var user = _UserList.FirstOrDefault(u => u.Id == userId);
            if (user != null)
            {
                int index = _UserList.IndexOf(user);
                _UserPermisionList[index] = newPermisions;
                return true;
            }
            return false;
        }



    }
}
