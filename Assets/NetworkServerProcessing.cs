using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using System.IO;

static public class NetworkServerProcessing
{

    static LinkedList<PlayerAccount> playerAccounts;

    const string PlayerAccountFileName = "PlayerAccounts.txt";

    #region Send and Receive Data Functions
    static public void ReceivedMessageFromClient(string msg, int clientConnectionID, TransportPipeline pipeline)
    {
        Debug.Log("Network msg received =  " + msg + ", from connection id = " + clientConnectionID + ", from pipeline = " + pipeline);

        string[] csv = msg.Split(',');
        int signal = int.Parse(csv[0]);

        if (signal == ClientToServerSignals.CreateAccount)
        {
            string name = csv[1];
            string pass = csv[2];

            bool nameMatchIsFound = false;
            foreach (PlayerAccount pa in playerAccounts)
            {
                if (pa.name == name)
                {
                    nameMatchIsFound = true;
                    break;
                }
            }

            if (nameMatchIsFound)
            {
                SendMessageToClient(ServerToClientSignals.AccountCreationFailedDueToNonUniqueName.ToString(), clientConnectionID, TransportPipeline.ReliableAndInOrder);
            }
            else
            {
                PlayerAccount newPlayerAccount = new PlayerAccount(name, pass);
                playerAccounts.AddLast(newPlayerAccount);
                SavePlayerAccounts();
                SendMessageToClient(ServerToClientSignals.AccountCreationSuccess.ToString(), clientConnectionID, TransportPipeline.ReliableAndInOrder);
            }

        }
        else if (signal == ClientToServerSignals.AccountLogin)
        {
            string name = csv[1];
            string pass = csv[2];

            bool nameMatchIsFound = false;
            // bool passwordMatches = false;
            foreach (PlayerAccount pa in playerAccounts)
            {
                if (pa.name == name)
                {
                    nameMatchIsFound = true;

                    if (pass == pa.password)
                    {
                        SendMessageToClient(ServerToClientSignals.AccountLoginSuccess.ToString(), clientConnectionID, TransportPipeline.ReliableAndInOrder);
                    }
                    else
                    {
                        SendMessageToClient(ServerToClientSignals.AccountLoginFailedDueToIncorrectPassword.ToString(), clientConnectionID, TransportPipeline.ReliableAndInOrder);
                    }
                    break;
                }
            }

            if (!nameMatchIsFound)
            {
                SendMessageToClient(ServerToClientSignals.AccountLoginFailedDueToNotFindingName.ToString(), clientConnectionID, TransportPipeline.ReliableAndInOrder);
            }

            // public const int AccountLoginSuccess = 3;
            // public const int AccountLoginFailedDueToNotFindingName = 4;
            // public const int AccountLoginFailedDueToIncorrectPassword = 5;

            // if (nameMatchIsFound && passwordMatches)
            // {
            //     SendMessageToClient(ServerToClientSignals.AccountLoginSuccess.ToString(), clientConnectionID, TransportPipeline.ReliableAndInOrder);
            // }
            // else if(!passwordMatches)
            // {

            // }
            // else if(!passwordMatches)
            // {
            //     PlayerAccount newPlayerAccount = new PlayerAccount(name, pass);
            //     playerAccounts.AddLast(newPlayerAccount);
            //     SavePlayerAccounts();
            //     SendMessageToClient(ServerToClientSignals.AccountCreationSuccess.ToString(), clientConnectionID, TransportPipeline.ReliableAndInOrder);
            // }

        }
        // else if (signifier == ClientToServerSignifiers.asd)
        // {

        // }

        //gameLogic.DoSomething();
    }
    static public void SendMessageToClient(string msg, int clientConnectionID, TransportPipeline pipeline)
    {
        networkServer.SendMessageToClient(msg, clientConnectionID, pipeline);
    }

    #endregion

    #region Connection Events

    static public void ConnectionEvent(int clientConnectionID)
    {
        Debug.Log("Client connection, ID == " + clientConnectionID);
    }
    static public void DisconnectionEvent(int clientConnectionID)
    {
        Debug.Log("Client disconnection, ID == " + clientConnectionID);
    }

    #endregion

    #region Setup
    static NetworkServer networkServer;
    static GameLogic gameLogic;

    static public void SetNetworkServer(NetworkServer NetworkServer)
    {
        networkServer = NetworkServer;
    }
    static public NetworkServer GetNetworkServer()
    {
        return networkServer;
    }
    static public void SetGameLogic(GameLogic GameLogic)
    {
        gameLogic = GameLogic;
    }

    static public void Init()
    {
        playerAccounts = new LinkedList<PlayerAccount>();

        string path = Application.persistentDataPath + Path.DirectorySeparatorChar + PlayerAccountFileName;

        if (File.Exists(path))
        {
            LoadPlayerAccounts(path);
        }
    }

    static public void LoadPlayerAccounts(string path)
    {
        StreamReader streamReader = new StreamReader(path);

        while (!streamReader.EndOfStream)
        {
            string line = streamReader.ReadLine();
            string[] csv = line.Split(',');

            string name = csv[0];
            string pass = csv[1];

            playerAccounts.AddLast(new PlayerAccount(name, pass));
        }

        streamReader.Close();
    }

    static public void SavePlayerAccounts()
    {
        string path = Application.persistentDataPath + Path.DirectorySeparatorChar + PlayerAccountFileName;
        StreamWriter streamWriter = new StreamWriter(path);

        foreach (PlayerAccount pa in playerAccounts)
        {
            streamWriter.WriteLine(pa.name + "," + pa.password);
        }

        streamWriter.Close();
    }



    #endregion
}

#region Network Msg Signals
static public class ClientToServerSignals
{
    public const int CreateAccount = 1;
    public const int AccountLogin = 2;
}

static public class ServerToClientSignals
{
    public const int AccountCreationSuccess = 1;
    public const int AccountCreationFailedDueToNonUniqueName = 2;
    public const int AccountLoginSuccess = 3;
    public const int AccountLoginFailedDueToNotFindingName = 4;
    public const int AccountLoginFailedDueToIncorrectPassword = 5;
}

#endregion

public class PlayerAccount
{
    public string name;
    public string password;

    public PlayerAccount(string name, string password)
    {
        this.name = name;
        this.password = password;
    }
}