using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using System.Data;
using TMS_IMSModule.Models;

namespace TMS_IMSModule.ApiServices
{
    public class WebServiceManager : Constants
    {
        IWebService webService;
        Global gb = new Global();
        public  WebServiceManager()
        {
            webService = new WebService();
        }
        public async Task<WebServiceResult<DataSet>> UserLoginAPI(string UserId, string Password, string IPAddress)
        {
            try
            {
                var data = JsonConvert.SerializeObject(new { UserId = UserId, Password = Password, IPAddress = IPAddress, });
                var result = await webService.PostAsync<DataSet>(UserLogin, data);
                return result;
            }
            catch(Exception ex)
            {
                gb.CreateLog("UserLoginAPI" + ex.Message);
                throw ex;
            }
        }

        public async Task<WebServiceResult<DataSet>> ExecuteQueryAPI(string commandText, string TransactionId, string Reason, string userid)
        {
            try
            {
                var data = JsonConvert.SerializeObject(new { commandText = commandText, TransactionId = TransactionId, Reason= Reason, userid= userid });
                var result = await webService.PostAsync<DataSet>(ExecuteQuery, data);
                return result;
            }
            catch (Exception ex)
            {
                gb.CreateLog("ExecuteQueryAPI" + ex.Message);
                throw ex;
            }
        }

        public async Task<WebServiceResult<DataSet>> ExecuteQueryAPI(string commandText, string TransactionId)
        {
            try
            {
                var data = JsonConvert.SerializeObject(new { commandText = commandText, TransactionId = TransactionId });
                var result = await webService.PostAsync<DataSet>(ExecuteQuery, data);
                return result;
            }
            catch (Exception ex)
            {
                gb.CreateLog("ExecuteQueryAPI" + ex.Message);
                throw ex;
            }
        }

        public async Task<WebServiceResult<DataSet>> ExecuteQueryAPI(string commandText, string TransactionId, string Reason, string time, string todaydate, string userid)
        {
            try
            {
                var data = JsonConvert.SerializeObject(new { commandText = commandText, TransactionId = TransactionId, Reason = Reason, time = time, todaydate = todaydate, userid = userid });
                var result = await webService.PostAsync<DataSet>(ExecuteQuery, data);
                return result;
            }
            catch (Exception ex)
            {
                gb.CreateLog("ExecuteQueryAPI" + ex.Message);
                throw ex;
            }
        }

        public async Task<WebServiceResult<DataSet>> ExecuteQueryAPI1(string commandText, string ID)
        {
            try
            {
                var data = JsonConvert.SerializeObject(new { commandText = commandText, ID = ID });
                var result = await webService.PostAsync<DataSet>(ExecuteQuery, data);
                return result;
            }
            catch (Exception ex)
            {
                gb.CreateLog("ExecuteQueryAPI1" + ex.Message);
                throw ex;
            }
        }

        public async Task<WebServiceResult<DataSet>> ExecuteQueryAPI(string commandText, string UserId, string Password, string Shift, string Category,string LoginTime, string LogoutTime, string ApplicationName, string IPAddress, string FailureReason, string PlazaID)
        {
            try
            {
                var data = JsonConvert.SerializeObject(new { commandText = commandText, UserId = UserId, Password = Password, Shift= Shift, Category= Category, LoginTime=LoginTime, LogoutTime= LogoutTime, ApplicationName= ApplicationName, IPAddress= IPAddress, FailureReason= FailureReason, PlazaID= PlazaID });
                var result = await webService.PostAsync<DataSet>(ExecuteQuery, data);
                return result;
            }
            catch (Exception ex)
            {
                gb.CreateLog("ExecuteQueryAPI" + ex.Message);
                throw ex;
            }
        }

        public async Task<WebServiceResult<DataSet>> ExecuteDataTableAPI(string commandText)
        {
            try
            {
                var data = JsonConvert.SerializeObject(new { commandText = commandText });
                var result = await webService.PostAsync<DataSet>(ExecuteDataTable, data);
                return result;
            }
            catch (Exception ex)
            {
                gb.CreateLog("ExecuteDataTableAPI" + ex.Message);
                throw ex;
            }
        }

        public async Task<WebServiceResult<DataSet>> ExecuteMaxDataDataTableAPI(string commandText , decimal Amount)
        {
            try
            {
                var data = JsonConvert.SerializeObject(new { commandText = commandText, Amount = Amount });
                var result = await webService.PostAsync<DataSet>(ExecuteMaxDataDataTable, data);
                return result;
            }
            catch (Exception ex)
            {
                gb.CreateLog("ExecuteMaxDataDataTableAPI" + ex.Message);
                throw ex;
            }
        }

        public async Task<WebServiceResult<DataSet>> ExecuteMaxDataDataTableFareAPI(string commandText, decimal Amount, decimal jouid)
        {
            try
            {
                var data = JsonConvert.SerializeObject(new { commandText = commandText, Amount = Amount, jouid = jouid });
                var result = await webService.PostAsync<DataSet>(ExecuteMaxDataDataTableFare, data);
                return result;
            }
            catch (Exception ex)
            {
                gb.CreateLog("ExecuteMaxDataDataTableFareAPI" + ex.Message);
                throw ex;
            }
        }

        public async Task<WebServiceResult<int>> ExecuteSingleQueryAPI(string commandText)
        {
            try
            {
                var data = JsonConvert.SerializeObject(new { commandText = commandText});
                var result = await webService.PostAsync<int>(ExecuteSingleQuery, data);
                return result;
            }
            catch (Exception ex)
            {
                gb.CreateLog("ExecuteSingleQueryAPI" + ex.Message);
                throw ex;
            }
        }

        public async Task<WebServiceResult<int>> ExecuteSqlTransactionAPI(string query1, string query2, string query3)
        {
            try
            {
                var data = JsonConvert.SerializeObject(new { query1 = query1, query2= query2, query3= query3});
                var result = await webService.PostAsync<int>(ExecuteSqlTransaction, data);
                return result;
            }
            catch (Exception ex)
            {
                gb.CreateLog("ExecuteSqlTransactionAPI" + ex.Message);
                throw ex;
            }
        }
    }
}