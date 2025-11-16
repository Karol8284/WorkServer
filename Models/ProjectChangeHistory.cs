using MAUIFolderFocker.Shared.Services.PasswordManager.Valiables;
using MAUIPasswordMenager.Shared.Services.Variables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkServer.Models
{
    public class ProjectChangeHistory
    {

        public string Id { get; set; }
        public ProjectChange ProjectChange { get; set; }
        public EnumDatatype OldValueType { get; set; }
        public string OldValue { get; set; }
        public EnumDatatype NewValueType { get; set; }
        public string NewValue { get; set; }
        public DateTime UpdatedAt { get; set; }

        //public ProjectChangeHistory(PasswordEntryEnum entryEnumToChange, object oldValue, object newValue)
        //{
        //    ProjectChange = new PasswordEntryEnum();
        //    OldValue = oldValue.ToString() ?? "null";
        //    NewValue = newValue.ToString() ?? "null";
        //}
        public ProjectChangeHistory(PasswordEntryEnum changeField, object oldValue, object newValue)
        {
            ProjectChange = changeField;
            OldValue = oldValue?.ToString() ?? "null";
            NewValue = newValue?.ToString() ?? "null";
            UpdatedAt = DateTime.Now;
        }
        public ProjectChangeHistory(int id, PasswordEntryEnum changeField, object oldValue, object newValue)
        {
            Id = id.ToString();
            ProjectChange = changeField;
            OldValue = oldValue?.ToString() ?? "null";
            NewValue = newValue?.ToString() ?? "null";
        }
        public T GetChangeType <T>()
        {
            return (T) Convert.ChangeType(OldValue, typeof(T));
        }
        public void  SaveChanges()
        {

        }









    }
}
