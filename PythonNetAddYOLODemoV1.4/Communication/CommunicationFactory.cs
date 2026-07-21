using System;
using System.Net;

namespace PythonNetAddYOLODemo.Communication
{
    public enum CommunicationMode
    {
        TcpServer,
        TcpClient,
        //UdpServer,
        //UdpClient
    }

    public static class CommunicationFactory
    {
        public static ICommunication Create(CommunicationMode mode, IPAddress ip, int port)
        {
            switch (mode)
            {
                case CommunicationMode.TcpServer:
                    return new TcpServer(ip, port);
                case CommunicationMode.TcpClient:
                    return new TcpClient(ip, port);
                //case CommunicationMode.UdpServer:
                //    return new UdpServer(ip, port);
                //case CommunicationMode.UdpClient:
                //    return new UdpClient(ip, port);
                default:
                    throw new NotSupportedException("不支持的通信模式");
            }
        }
    }
}