using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Dominio.Ventas
{
    /// <summary>
    /// Clase de Ruta
    /// </summary>
    public class Ruta
    {
        public Ruta()
        {

        }

        public Ruta(string pCodigoRuta, string pNombreRuta)
        {
            _codigoRuta = pCodigoRuta;
            _nombreRuta = pNombreRuta;
        }

        #region Campos
        private string _codigoRuta = "";
        public string CodigoRuta
        {
            get { return _codigoRuta; }
            set { _codigoRuta = value; }
        }

        private string _nombreRuta = "";
        public string NombreRuta
        {
            get { return _nombreRuta; }
            set { _nombreRuta = value; }
        }

        private List<int> _difPedFac = new List<int>();
        public List<int> DifPedFac
        {
            get { return _difPedFac; }
            set { _difPedFac = value; }
        }

        private List<int> _difFacDes = new List<int>();
        public List<int> DifFacDes
        {
            get { return _difFacDes; }
            set { _difFacDes = value; }
        }

        private List<int> _difDesEnt = new List<int>();
        public List<int> DifDesEnt
        {
            get { return _difDesEnt; }
            set { _difDesEnt = value; }
        }

        private List<int> _difPedEnt = new List<int>();
        public List<int> DifPedEnt
        {
            get { return _difPedEnt; }
            set { _difPedEnt = value; }
        }

        public double PromedioPedFac
        {
            get
            {
                int sum = 0;
                foreach (int i in _difPedFac)
                {
                    sum += i;
                }

                return Double.Parse(Math.Round((double)sum / (double)_difPedFac.Count, 2).ToString());
            }
        }

        public double PromedioFacDes
        {
            get
            {
                var sum = 0;
                foreach (int i in _difFacDes)
                {
                    sum += i;
                }

                return Double.Parse(Math.Round((double)sum / (double)_difFacDes.Count, 2).ToString());
            }
        }

        public double PromedioDesEnt
        {
            get
            {
                var sum = 0;
                foreach (int i in _difDesEnt)
                {
                    sum += i;
                }

                return Double.Parse(Math.Round((double)sum / (double)_difDesEnt.Count, 2).ToString());
            }
        }

        public double PromedioPedEnt
        {
            get
            {
                var sum = 0;
                foreach (int i in _difPedEnt)
                {
                    sum += i;
                }

                return Double.Parse(Math.Round((double)sum / (double)_difPedEnt.Count, 2).ToString());
            }
        }
        #endregion
    }
}