using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WixardWPF.Core;
using WixardWPF.MVVM.Model;

namespace WixardWPF.MVVM.ViewModel
{
    class MainViewModel : ObservableObject
    {
        public ObservableCollection<MessageModel> Messages { get; set; }
        public ObservableCollection<ContactModel> Contacts { get; set; }

        /* Commands */
        public RelayCommand SendCommand { get; set; }


        private ContactModel selectedContact;
        public ContactModel SelectedContact
        {
            get { return selectedContact; }
            set 
            { 
                selectedContact = value;
                OnPropertyChanged();
            }
        }


        private string message;
        public string Message
        {
            get { return message; }
            set 
            { 
                message = value;
                OnPropertyChanged();
            }
        }
        

        public MainViewModel()
        {
            Messages = new ObservableCollection<MessageModel>();
            Contacts = new ObservableCollection<ContactModel>();

            SendCommand = new RelayCommand(o =>
            {
                Messages.Add(new MessageModel
                {
                    Message = Message,
                    FirstMessage = false
                });

                Message = "";
            });

            Contacts.Add(new ContactModel()
            {
                Username = "Nikol",
                ImageSource = "https://scontent.fsdv1-2.fna.fbcdn.net/v/t39.30808-6/275240670_5625571557458778_7090752576278090953_n.jpg?_nc_cat=108&ccb=1-7&_nc_sid=5f2048&_nc_ohc=7oz7Ro7cnoUQ7kNvgE-yjjx&_nc_ht=scontent.fsdv1-2.fna&oh=00_AYBdtkGmeDHLoO9A7cgcUPJZDBGCuMxuGn1o4w1Gxu8QDA&oe=664D77E7",
                Messages = Messages
            });

            Messages.Add(new MessageModel
            {
                Username = "Nikol",
                UsernameColor = "#409aff",
                ImageSource = "https://scontent.fsdv1-2.fna.fbcdn.net/v/t39.30808-6/275240670_5625571557458778_7090752576278090953_n.jpg?_nc_cat=108&ccb=1-7&_nc_sid=5f2048&_nc_ohc=7oz7Ro7cnoUQ7kNvgE-yjjx&_nc_ht=scontent.fsdv1-2.fna&oh=00_AYBdtkGmeDHLoO9A7cgcUPJZDBGCuMxuGn1o4w1Gxu8QDA&oe=664D77E7",
                Message = "Sasi",
                Time = DateTime.Now,
                IsNativeOrigin = false,
                FirstMessage = true
            });

            for (int i = 0; i < 3; i++)
            {
                Messages.Add(new MessageModel
                {
                    Username = "Nikol",
                    UsernameColor = "#409aff",
                    ImageSource = "https://scontent.fsdv1-2.fna.fbcdn.net/v/t39.30808-6/275240670_5625571557458778_7090752576278090953_n.jpg?_nc_cat=108&ccb=1-7&_nc_sid=5f2048&_nc_ohc=7oz7Ro7cnoUQ7kNvgE-yjjx&_nc_ht=scontent.fsdv1-2.fna&oh=00_AYBdtkGmeDHLoO9A7cgcUPJZDBGCuMxuGn1o4w1Gxu8QDA&oe=664D77E7",
                    Message = $"Padla {i}",
                    Time = DateTime.Now,
                    IsNativeOrigin = false,
                    FirstMessage = false
                });
            }

            for (int i = 0; i < 4; i++)
            {
                Messages.Add(new MessageModel
                {
                    Username = "Alvarez",
                    UsernameColor = "#409aff",
                    ImageSource = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTesjUuOIi0qM7o8a-VfK496cJdsPWjjH23LrO_aP_8Fw&s",
                    Message = $"papaya {i}",
                    Time = DateTime.Now,
                    IsNativeOrigin = true,
                });
            }

            Messages.Add(new MessageModel
            {
                Username = "Alvarez",
                UsernameColor = "#409aff",
                ImageSource = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTesjUuOIi0qM7o8a-VfK496cJdsPWjjH23LrO_aP_8Fw&s",
                Message = "Last",
                Time = DateTime.Now,
                IsNativeOrigin = true,
            });
        }
    }
}