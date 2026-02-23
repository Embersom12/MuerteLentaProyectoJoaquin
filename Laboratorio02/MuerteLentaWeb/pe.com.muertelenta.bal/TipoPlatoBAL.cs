using pe.com.muertelenta.bo;
using pe.com.muertelenta.dal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pe.com.muertelenta.bal
{
    public class TipoPlatoBAL
    {
        //creamos un objeto de TipoPlatoDAL
        TipoPlatoDAL dal = new TipoPlatoDAL();

        //creamos funciones para las operaciones
        public List<TipoPlatoBO> findAll()
        {
            return dal.findAll();
        }

        public List<TipoPlatoBO> findAllCustom()
        {
            return dal.findAllCustom();
        }

        public bool add(TipoPlatoBO obj)
        {
            return dal.add(obj);
        }
        public TipoPlatoBO findById(int id)
        {
            return dal.findById(id);
        }
        public bool update(TipoPlatoBO obj, int id)
        {
            return dal.update(obj, id);
        }

        public bool delete(int id)
        {
            return dal.delete(id);
        }

        public bool enable(int id)
        {
            return dal.enable(id);
        }

        public int setCode()
        {
            return dal.setCode();
        }
    }
}
