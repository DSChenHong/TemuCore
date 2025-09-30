using System;
using System.Collections.Generic;
using System.Text;

namespace TemuCore3.Clients
{
    public class TemuClient
    {
        protected readonly Configuration Configuration;

        public TemuClient(Configuration configuration) { 
            Configuration = configuration;
        }

       

        private Order _Order;

        public Order Order
        {
            get
            {
                if (_Order == null)
                {
                    _Order = new Order(Configuration);
                }

                return _Order;
            }
        }



        private Ship _Ship;

        public Ship Ship
        {
            get
            {
                if (_Ship == null)
                {
                    _Ship = new Ship(Configuration);
                }

                return _Ship;
            }
        }



    }
}
