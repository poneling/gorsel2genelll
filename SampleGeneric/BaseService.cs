using SampleGeneric.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleGeneric
{
    public class BaseService
    {

        public void WriteData<K>(K entity) where K:class 
        {
            Console.WriteLine(entity.ToString());
        }

        public void ScopedWriteData<S>(S entity)  where S:IScope
        {
            Console.WriteLine(entity.ToString());
        }

        //Eğer generic bir metod yazmış olmasaydım her tür için ayrı ayrı metod tanımlamam gerekecekti
        public void WritePersonData(Person p) {
            p.ToString();
        }


    }

}

/*
 B:A
C:A
 A
 
where X:A

 */

