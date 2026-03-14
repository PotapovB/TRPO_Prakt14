using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TRPO_Prakt12.Models
{
    public class User : ObservableObject
    {
        private int _id;
        public int Id 
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }
        private string _login;
        public string Login 
        {
            get => _login;
            set => SetProperty(ref _login, value);
        }
        private string _username;
        public string Username 
        { 
            get =>_username;
            set => SetProperty(ref _username, value);
        }
        private string _email;
        public string Email
        { 
            get => _email;
            set => SetProperty(ref _email, value);
        }
        private string _password;
        public string Password
        { 
            get=>_password;
            set=>SetProperty(ref _password, value);
        }
        private DateTime _createdat;
        public DateTime CreatedAt 
        { 
            get=>_createdat;
            set=>SetProperty(ref _createdat,value);
        }

        private UserProfile? _userProfile;
        public UserProfile? UserProfile
        {
            get => _userProfile;
            set => SetProperty(ref _userProfile, value);
        }

        private int _roleId;
        public int RoleId
        {
            get => _roleId;
            set => SetProperty(ref _roleId, value);
        }

        private Role _role;
        public Role Role
        {
            get => _role;
            set => SetProperty(ref _role, value);
        }
        private ObservableCollection<UserInterestGroup> _userInterestGroups;
        public ObservableCollection<UserInterestGroup> UserInterestGroups
        {
            get => _userInterestGroups;
            set => SetProperty(ref _userInterestGroups, value);
        }
    }
}
