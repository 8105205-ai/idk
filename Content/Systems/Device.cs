using MFM.Content.Tiles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;

namespace MFM.Content.Systems
{
    public class Device // базовый класс для всех устройств, которые могут быть подключены к сети
    {
        public float power;
        public List<Device> connected = new List<Device>();
        public Point16 pos;
        public int id; 
        public static int usage = 0; 
        public String name; 

        public Device(float power, Point16 pos, String name) 
        {
            this.power = power;
            this.pos = pos;
            id = usage; 
            usage++; 
            this.name = name; 
        }

        public virtual void Update()
        {
            
            
        }
        public void Connect(Device device)
        {
            if (connected == null || !connected.Contains(device))
            {
                connected.Add(device);
                device.connected.Add(this);
            }
            else if (connected.Contains(device))
            {
                connected.Remove(device);
                device.connected.Remove(this);
            }
        }


        public List<Device> allConected()
        {
            HashSet<Device> visited = new HashSet<Device>();
            Queue<Device> queue = new Queue<Device>();

            queue.Enqueue(this);
            visited.Add(this);

            while (queue.Count > 0)
            {
                Device current = queue.Dequeue();

                if (current is SwitchDevice sw && !sw.Enabled)
                {
                    continue;
                }

                foreach (Device neighbor in current.connected)
                {
                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }

            return visited.ToList();
        }

        public float netPower()
        {
            List<Device> con = this.allConected();
            float spower = 0;
            foreach (Device device in con)
            {
                spower += device.power;
            }
            return spower;
        }

        public float GetPureConstantBalance()
        {
            float sum = 0;
            var net = this.allConected();
            foreach (var d in net)
            {
                if (!(d is BatteryDevice)) sum += d.power;
            }
            return sum;
        }

        public bool isActive()
        {
            if (this.netPower() >= 0) return true;
            return false;
        }
    }
}
