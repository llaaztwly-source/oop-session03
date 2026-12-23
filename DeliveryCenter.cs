using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session03
{
        public class DeliveryCenter
        {
            private Shipment[] _shipments;
            private int _count;

            public string CenterName { get; set; }
            // Aggregation: Driver exists independently of DeliveryCenter
            public Driver Driver { get; set; }

            public DeliveryCenter(string centerName, int capacity = 10)
            {
                CenterName = centerName;
                _shipments = new Shipment[capacity];
                _count = 0;
            }
            public Shipment this[int index] => (index >= 0 && index < _count) ? _shipments[index] : null;

            public Shipment this[string trackingCode]
            {
                get
                {
                    for (int i = 0; i < _count; i++)
                    {
                        if (_shipments[i].TrackingCode == trackingCode)
                            return _shipments[i];
                    }
                    return null;
                }
            }

            public void AddShipment(Shipment shipment)
            {
                if (_count < _shipments.Length)
                {
                    _shipments[_count++] = shipment;
                }
            }

            public void RemoveShipment(string trackingCode)
            {
                for (int i = 0; i < _count; i++)
                {
                    if (_shipments[i].TrackingCode == trackingCode)
                    {
                        for (int j = i; j < _count - 1; j++)
                            _shipments[j] = _shipments[j + 1];
                        _shipments[--_count] = null;
                        break;
                    }
                }
            }

            // Dynamic Binding: no type-checking
            public void PrintAllShipments()
            {
                Console.WriteLine("Delivery Center");
                Console.WriteLine($"Driver: {Driver?.FullName}\n");

                for (int i = 0; i < _count; i++)
                {
                    _shipments[i].PrintShipment();
                }
            }
        }
    }
