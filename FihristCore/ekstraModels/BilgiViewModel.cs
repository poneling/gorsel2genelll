using FihristCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace FihristCore.ekstraModels
{
    public class BilgiViewModel
    {
        public string PersonFullname { get; set; }
        public string InfoTypeName { get; set; }
        public string Value { get; set; }
        public BilgiViewModel(Info i, List<Person> kList, List<Models.InfoType> itList)
        {
            var kisi = kList.FirstOrDefault(x => x.Id == i.PersonId);
            var it = itList.FirstOrDefault(x => x.Id == i.InfoTypeId);

            PersonFullname = kisi is null ? "" : kisi.FullName;
            InfoTypeName = it is null ? "" : it.Name;
            Value = i.Value;
        }


    }
}
