using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultipleInheritanceInterfaces
{
    interface IPhoneBasic
    {
        void Calling();
        void Receiving();
        void SendMsgs();
        void EndCall();

    }
    class iphoneSE:IPhoneBasic
    {
        public void Calling()
        {
            Console.WriteLine("IphoneSE is calling");
        }
        public void Receiving()
        {
            Console.WriteLine("IPhoneSE is Receiving the calls");
        }
        public void SendMsgs()
        {
            Console.WriteLine("IPhoneSE is sending messages");
        }
        public void EndCall()
        {
            Console.WriteLine("IPhoneSE is end call");
        }
    }
    interface IPhoneAdvanced
    {
        void FaceID();
        void VideoCalling();
        void AirDrop();

    }
    class Iphone16:IPhoneBasic,IPhoneAdvanced
    {
        public void Calling()
        {
            Console.WriteLine("IPhone16 is calling");
        }
        public void Receiving()
        {
            Console.WriteLine("IPhone16 is Receiving the calls");
        }
        public void SendMsgs()
        {
            Console.WriteLine("IPhone16 is sending the messages");
        }
        public void EndCall()
        {
            Console.WriteLine("IPhone16 is ending the calls");
        }

        public void FaceID()
        {
            Console.WriteLine("IPhone16 Face ID Authentication");
        }
        public void VideoCalling()
        {
            Console.WriteLine("IPhone16 supports video calling");
        }
        public void AirDrop()
        {
            Console.WriteLine("IPhone16 Airdrop is sharing files");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            IPhoneBasic obj = new iphoneSE();
            obj.Calling();
            obj.Receiving();
            obj.SendMsgs();
            obj.EndCall();
            obj = new Iphone16();
            obj.Calling();
            obj.Receiving();
            obj.SendMsgs();
            obj.EndCall();
            IPhoneAdvanced obj2 = new Iphone16();
            obj2.FaceID();
            obj2.VideoCalling();
            obj2.AirDrop();

        }
    }
}
