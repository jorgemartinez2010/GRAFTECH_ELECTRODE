using GRAFTECH.Models;
using GRAFTECH.Models.res;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Serilog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;

namespace GRAFTECH.Services
{
    public class SqlService
    {
        string connectionString = ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;
        public Result<List<OrderSelect>> GetOrdersSelect()
        {
            string message = "";
            List<OrderSelect> orderList = new List<OrderSelect>();
            try
            {

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand("sps_Order_Preset_List", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 20;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    OrderSelect order = new OrderSelect()
                                    {
                                        Order_ID = reader.GetInt32(reader.GetOrdinal("Order_ID")),
                                        Short_Name = reader.GetString(reader.GetOrdinal("Short_Name")),
                                        Order_Number = reader.GetString(reader.GetOrdinal("Order_Number"))
                                    };
                                    orderList.Add(order);
                                }
                                return Result<List<OrderSelect>>.Success(orderList);
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Log.Error($"Error al consultar la base de datos: {ex.Message} \nError en stored procedure: sps_Order_Preset_List");
                message = "Ocurrio un error al consultar la base de datos";
            }
            catch (TimeoutException te)
            {
                Log.Error($"Error de timeout al ejecutar la consulta: {te.Message} \nError en stored procedure: sps_Order_Preset_List");
                message = "La consulta tardó demasiado en ejecutarse.";
            }
            catch (InvalidCastException ix)
            {
                Log.Error($"Error de conversión al ejecutar la consulta: {ix.Message} \nError en stored procedure: sps_Order_Preset_List");
                message = "Error al convertir los datos de la base.";
            }
            catch (InvalidOperationException ioex)
            {
                Log.Error($"Error de operación al ejecutar la consulta: {ioex.Message} \nError en stored procedure: sps_Order_Preset_List");
                message = "Operación inválida al ejecutar la consulta.";
            }
            catch (Exception ex)
            {
                Log.Error($"Error inesperado al ejecutar metodo GetOrdersSelect(): {ex.Message}");
                message = ex.Message;
            }

            return Result<List<OrderSelect>>.Failure(message);
        }
        public Result<OrderDetail> GetOrderDetails(int Order_ID)
        {
            string message = "";
            OrderDetail order = new OrderDetail();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand("sps_Order_Preset_EL", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 20;
                        cmd.Parameters.Add(new SqlParameter("@ID", Order_ID));

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                if (reader.Read())
                                {
                                    order = new OrderDetail()
                                    {
                                        Order_ID = reader.GetInt32(reader.GetOrdinal("Order_ID")),
                                        Measure = reader.GetString(reader.GetOrdinal("Size_Code")),
                                        Socket = reader.GetString(reader.GetOrdinal("Socket_Description")),
                                        MeasurementSystemCode = reader.GetString(reader.GetOrdinal("Measurement_System_Code")),
                                        PiecesPerTruck = reader.GetInt32(reader.GetOrdinal("Electrode_Per_Truck")),
                                        PiecesPerPallet = reader.IsDBNull(reader.GetOrdinal("Pieces_Per_Pallet")) ? 0 : reader.GetByte(reader.GetOrdinal("Pieces_Per_Pallet")),
                                        Language_Code = reader.GetString(reader.GetOrdinal("Language_Code")),
                                        Package_Dunnage_ID = reader.IsDBNull(reader.GetOrdinal("Package_Dunnage_ID")) ? 0 : reader.GetInt32(reader.GetOrdinal("Package_Dunnage_ID")),
                                        Ship_Flag = reader.GetByte(reader.GetOrdinal("Ship_Flag")),
                                        PIN_PN_1_MONTERREY = reader.GetString(reader.GetOrdinal("PIN_PN_1_MONTERREY")),
                                        Precet = reader.GetString(reader.GetOrdinal("Precet"))
                                    };
                                }
                            }
                            return Result<OrderDetail>.Success(order);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Log.Error($"Error al consultar la base de datos: {ex.Message} \nError en stored procedure: sps_Order_Preset_EL con parametro: {Order_ID}");
                message = "Ocurrio un error al consultar la base de datos";
            }
            catch (TimeoutException ex)
            {
                Log.Error($"Error de timeout al ejecutar la consulta: {ex.Message} \nError en stored procedure: sps_Order_Preset_EL con parametro: {Order_ID}");
                message = "La consulta tardó demasiado en ejecutarse.";
            }
            catch (InvalidCastException ex)
            {
                Log.Error($"Error de conversión al ejecutar la consulta: {ex.Message} \nError en stored procedure: sps_Order_Preset_EL con parametro: {Order_ID}");
                message = "Error al convertir los datos de la base.";
            }
            catch (InvalidOperationException ex)
            {
                Log.Error($"Error de operación inválida al ejecutar la consulta: {ex.Message} \nError en stored procedure: sps_Order_Preset_EL con parametro: {Order_ID}");
                message = "Operación inválida al ejecutar la consulta.";
            }
            catch (Exception ex)
            {
                Log.Error($"Error inesperado al ejecutar la consulta: {ex.Message} \nError en GetOrderDetails()");
                message = ex.Message;
            }

            return Result<OrderDetail>.Failure(message);
        }
        public Result<List<ElectrodeDetail>> GetElectrodeDetail(int Order_ID)
        {
            string message = "";
            List<ElectrodeDetail> ElectrodeDetailList = new List<ElectrodeDetail>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand("spr_Detail_Preset_EL", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 20;
                        cmd.Parameters.Add(new SqlParameter("@ID", Order_ID));

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    ElectrodeDetail order = new ElectrodeDetail()
                                    {
                                        Order_Detail_Id = reader.IsDBNull(reader.GetOrdinal("Order_Detail_Id")) ? 0 : reader.GetInt32(reader.GetOrdinal("Order_Detail_Id")),
                                        FO_Number = reader.IsDBNull(reader.GetOrdinal("FO_Number")) ? "" : reader.GetString(reader.GetOrdinal("FO_Number")),
                                        BOS_Number = reader.IsDBNull(reader.GetOrdinal("BOS_Number")) ? "" : reader.GetString(reader.GetOrdinal("BOS_Number")),
                                        Mch_Pin_Number = reader.IsDBNull(reader.GetOrdinal("Mch_Pin_Number")) ? "" : reader.GetString(reader.GetOrdinal("Mch_Pin_Number")),
                                        Mch_Pin_Precet_Reading = reader.IsDBNull(reader.GetOrdinal("Mch_Pin_Precet_Reading")) ? 0 : reader.GetFloat(reader.GetOrdinal("Mch_Pin_Precet_Reading")),
                                        Mch_Torque_Value = reader.IsDBNull(reader.GetOrdinal("Mch_Torque_Value")) ? 0 : reader.GetFloat(reader.GetOrdinal("Mch_Torque_Value")),
                                        Pallet_Number = reader.IsDBNull(reader.GetOrdinal("Pallet_Number")) ? 0 : reader.GetInt32(reader.GetOrdinal("Pallet_Number")),
                                        Truck_Number = reader.IsDBNull(reader.GetOrdinal("Truck_Number")) ? 0 : reader.GetInt32(reader.GetOrdinal("Truck_Number")),
                                        Language_Code = reader.IsDBNull(reader.GetOrdinal("Language_Code")) ? "" : reader.GetString(reader.GetOrdinal("Language_Code")),
                                        Stencil_Id = reader.IsDBNull(reader.GetOrdinal("Stencil_Id")) ? "" : reader.GetString(reader.GetOrdinal("Stencil_Id")),
                                        First_Piece_In_Pallet = reader.IsDBNull(reader.GetOrdinal("First_Piece_In_Pallet")) ? "" : reader.GetString(reader.GetOrdinal("First_Piece_In_Pallet")),
                                        ORDER_PALLET_LANG = reader.IsDBNull(reader.GetOrdinal("ORDER_PALLET_LANG")) ? "" : reader.GetString(reader.GetOrdinal("ORDER_PALLET_LANG")),
                                        ElectPrint = reader.IsDBNull(reader.GetOrdinal("ElectPrint")) ? "" : reader.GetString(reader.GetOrdinal("ElectPrint"))
                                    };
                                    ElectrodeDetailList.Add(order);
                                }
                            }
                            return Result<List<ElectrodeDetail>>.Success(ElectrodeDetailList);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Log.Error($"Error al consultar la base de datos: {ex.Message} \nError en stored procedure: spr_Detail_Preset_EL con parametro: {Order_ID}");
                message = "Ocurrio un error al consultar la base de datos";
            }
            catch (TimeoutException ex)
            {
                Log.Error($"Error de timeout al ejecutar la consulta: {ex.Message} \nError en stored procedure: spr_Detail_Preset_EL con parametro: {Order_ID}");
                message = "La consulta tardó demasiado en ejecutarse.";
            }
            catch (InvalidCastException ex)
            {
                Log.Error($"Error de conversión al ejecutar la consulta: {ex.Message} \nError en stored procedure: spr_Detail_Preset_EL con parametro: {Order_ID}");
                message = "Error al convertir los datos de la base.";
            }
            catch (InvalidOperationException ex)
            {
                Log.Error($"Error de operación inválida al ejecutar la consulta: {ex.Message} \nError en stored procedure: spr_Detail_Preset_EL con parametro: {Order_ID}");
                message = "Operación inválida al ejecutar la consulta.";
            }
            catch (Exception ex)
            {
                Log.Error($"Error inesperado al ejecutar la consulta: {ex.Message} \nError en metodo GetElectrodeDetail()");
                message = ex.Message;
            }

            return Result<List<ElectrodeDetail>>.Failure(message);
        }
        public Result<bool> VerifyElectrodes(int Order_ID)
        {
            string message = "";
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand("spa_Verify_Electrodes", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 20;
                        cmd.Parameters.Add(new SqlParameter("@Order_ID", Order_ID));

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            int result = cmd.ExecuteNonQuery();
                            return Result<bool>.Success(true);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Log.Error($"Error al consultar la base de datos: {ex.Message} \nError en stored procedure: spa_Verify_Electrodes con parametro: {Order_ID}");
                message = "Ocurrio un error al consultar la base de datos";
            }
            catch (TimeoutException ex)
            {
                Log.Error($"Error de timeout al ejecutar la consulta: {ex.Message} \nError en stored procedure: spa_Verify_Electrodes con parametro: {Order_ID}");
                message = "La consulta tardó demasiado en ejecutarse.";
            }
            catch (InvalidCastException ex)
            {
                Log.Error($"Error de conversión al ejecutar la consulta: {ex.Message} \nError en stored procedure: spa_Verify_Electrodes con parametro: {Order_ID}");
                message = "Error al convertir los datos de la base.";
            }
            catch (InvalidOperationException ex)
            {
                Log.Error($"Error de operación inválida al ejecutar la consulta: {ex.Message} \nError en stored procedure: spa_Verify_Electrodes con parametro: {Order_ID}");
                message = "Operación inválida al ejecutar la consulta.";
            }
            catch (Exception ex)
            {
                Log.Error($"Error inesperado al ejecutar la consulta: {ex.Message} \nError en metodo VerifyElectrodes()");
                message = ex.Message;
            }

            return Result<bool>.Failure(message);
        }
        public Result<bool> RecalculatePallets(int Order_ID)
        {
            string message = "";
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand("spu_Recalculate_Order_Detail_Pallets", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 20;
                        cmd.Parameters.Add(new SqlParameter("@Order_Id", Order_ID));

                        int result = cmd.ExecuteNonQuery();
                        return Result<bool>.Success(true);
                    }
                }
            }
            catch (SqlException ex)
            {
                Log.Error($"Error al consultar la base de datos: {ex.Message} \nError en stored procedure: spu_Recalculate_Order_Detail_Pallets con parametro: {Order_ID}");
                message = "Ocurrio un error al consultar la base de datos";
            }
            catch (TimeoutException ex)
            {
                Log.Error($"Error de timeout al ejecutar la consulta: {ex.Message} \nError en stored procedure: spu_Recalculate_Order_Detail_Pallets con parametro: {Order_ID}");
                message = "La consulta tardó demasiado en ejecutarse.";
            }
            catch (InvalidCastException ex)
            {
                Log.Error($"Error de conversión al ejecutar la consulta: {ex.Message} \nError en stored procedure: spu_Recalculate_Order_Detail_Pallets con parametro: {Order_ID}");
                message = "Error al convertir los datos de la base.";
            }
            catch (InvalidOperationException ex)
            {
                Log.Error($"Error de operación inválida al ejecutar la consulta: {ex.Message} \nError en stored procedure: spu_Recalculate_Order_Detail_Pallets con parametro: {Order_ID}");
                message = "Operación inválida al ejecutar la consulta.";
            }
            catch (Exception ex)
            {
                Log.Error($"Error inesperado al ejecutar la consulta: {ex.Message} \nError en metodo RecalculatePallets()");
                message = ex.Message;
            }

            return Result<bool>.Failure(message);
        }
        public Result<string> GetPinPn(string PinId)
        {
            string message = "";
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand("sps_Precet_PinPN", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 20;
                        cmd.Parameters.Add(new SqlParameter("@PinId", PinId));

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                if (reader.Read())
                                {
                                    string PinPnLn = reader.GetString(reader.GetOrdinal("PinPN")).ToString();
                                    return Result<string>.Success(PinPnLn);
                                }
                            }
                        }
                    }
                }
                return Result<string>.Failure("No se encontraron resultados");
            }
            catch (SqlException ex)
            {
                message = "Ocurrio un error al consultar la base de datos";
                Log.Error($"Error al consultar la base de datos: {ex.Message} \nError en stored procedure: sps_Precet_PinPN enviando parametro @PinId={PinId}");
            }
            catch (TimeoutException ex)
            {
                message = "La consulta tardó demasiado en ejecutarse.";
                Log.Error($"Error de timeout al ejecutar la consulta: {ex.Message} \nError en stored procedure: sps_Precet_PinPN enviando parametro @PinId={PinId}");
            }
            catch (InvalidCastException ex)
            {
                message = "Error al convertir los datos de la base.";
                Log.Error($"Error de conversión al ejecutar la consulta: {ex.Message} \nError en stored procedure: sps_Precet_PinPN enviando parametro @PinId={PinId}");
            }
            catch (InvalidOperationException ex)
            {
                message = "Operación inválida al ejecutar la consulta.";
                Log.Error($"Error de operación inválida al ejecutar la consulta: {ex.Message} \nError en stored procedure: sps_Precet_PinPN enviando parametro @PinId={PinId}");
            }
            catch (Exception ex)
            {
                message = ex.Message;
                Log.Error($"Error inesperado al ejecutar la consulta: {ex.Message} \nError en metodo GetPinPn()");
            }

            return Result<string>.Failure(message);
        }
        public int ExistsNiple(string NipleId, string FO_Number)
        {
            string message = "";

            int yearDigit = Convert.ToInt32(NipleId.Substring(1, 1));
            string actualYear = DateTime.Today.Year.ToString();
            actualYear = actualYear.Remove(3);
            actualYear = actualYear + yearDigit.ToString();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand("spe_Niple_EL", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 20;
                        cmd.Parameters.Add(new SqlParameter("@Pin_Year", actualYear));
                        cmd.Parameters.Add(new SqlParameter("@PinLbl", NipleId));
                        cmd.Parameters.Add(new SqlParameter("@FO_Number", FO_Number));

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                if (reader.Read())
                                {
                                    int valueExists = reader.GetInt32(reader.GetOrdinal(""));
                                    return valueExists;
                                }
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                message = "Ocurrio un error al consultar la base de datos";
                Log.Error($"Error al consultar la base de datos: {ex.Message} \nError en stored procedure: spe_Niple_EL enviando parametros @Pin_Year={actualYear}, @PinLbl={NipleId}, @FO_Number={FO_Number}");
            }
            catch (TimeoutException ex)
            {
                Log.Error($"Error de timeout al ejecutar la consulta: {ex.Message} \nError en stored procedure: spe_Niple_EL enviando parametros @Pin_Year={actualYear}, @PinLbl={NipleId}, @FO_Number={FO_Number}");
                message = "La consulta tardó demasiado en ejecutarse.";
            }
            catch (InvalidCastException ex)
            {
                Log.Error($"Error de conversión al ejecutar la consulta: {ex.Message} \nError en stored procedure: spe_Niple_EL enviando parametros @Pin_Year={actualYear}, @PinLbl={NipleId}, @FO_Number={FO_Number}");
                message = "Error al convertir los datos de la base.";
            }
            catch (InvalidOperationException ex)
            {
                Log.Error($"Error de operación inválida al ejecutar la consulta: {ex.Message} \nError en stored procedure: spe_Niple_EL enviando parametros @Pin_Year={actualYear}, @PinLbl={NipleId}, @FO_Number={FO_Number}");
                message = "Operación inválida al ejecutar la consulta.";
            }
            catch (Exception ex)
            {
                Log.Error($"Error inesperado al ejecutar la consulta: {ex.Message} \nError en metodo ExistsNiple()");
                message = ex.Message;
            }

            return 0;
        }
        public Result<string> InsertPresetPinsMchMaster(int Order_ID, string BosNumber, string SizeCode, int Package, string PinNumber, decimal Lecture, decimal Torque)
        {
            string message = "";
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand("spi_Detail_Preset_EL", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 20;
                        cmd.Parameters.Add(new SqlParameter("@Order_Id", Order_ID));
                        cmd.Parameters.Add(new SqlParameter("@BOS_Number", BosNumber));
                        cmd.Parameters.Add(new SqlParameter("@Size_Code", SizeCode));
                        cmd.Parameters.Add(new SqlParameter("@PackageDunnage", Package));
                        cmd.Parameters.Add(new SqlParameter("@PinLbl", PinNumber));
                        cmd.Parameters.Add(new SqlParameter("@PinReading", Lecture));
                        cmd.Parameters.Add(new SqlParameter("@PinTorque", Torque));

                        int result = cmd.ExecuteNonQuery();
                        return Result<string>.Success("Exitoso");
                    }
                }
            }
            catch (SqlException ex)
            {
                /*System.Data.SqlClient.SqlException: 'El nombre de columna 'Sizecode' no es válido.
El nombre de columna 'IECNUMBER' no es válido.'*/
                Log.Error($"Error al consultar la base de datos: {ex.Message} \nError en stored procedure: spi_Detail_Preset_EL enviando parametros @Order_Id={Order_ID}, @BOS_Number={BosNumber}, @Size_Code={SizeCode}, @PackageDunnage={Package}, @PinLbl={PinNumber}, @PinReading={Lecture}, @PinTorque={Torque}");
                message = "Ocurrio un error al consultar la base de datos";
            }
            catch (TimeoutException ex)
            {
                Log.Error($"Error de timeout al ejecutar la consulta: {ex.Message} \nError en stored procedure: spi_Detail_Preset_EL enviando parametros @Order_Id={Order_ID}, @BOS_Number={BosNumber}, @Size_Code={SizeCode}, @PackageDunnage={Package}, @PinLbl={PinNumber}, @PinReading={Lecture}, @PinTorque={Torque}");
                message = "La consulta tardó demasiado en ejecutarse.";
            }
            catch (InvalidCastException ex)
            {
                Log.Error($"Error de conversión al ejecutar la consulta: {ex.Message} \nError en stored procedure: spi_Detail_Preset_EL enviando parametros @Order_Id={Order_ID}, @BOS_Number={BosNumber}, @Size_Code={SizeCode}, @PackageDunnage={Package}, @PinLbl={PinNumber}, @PinReading={Lecture}, @PinTorque={Torque}"); 
                message = "Error al convertir los datos de la base.";
            }
            catch (InvalidOperationException ex)
            {
                Log.Error($"Error de operación inválida al ejecutar la consulta: {ex.Message} \nError en stored procedure: spi_Detail_Preset_EL enviando parametros @Order_Id={Order_ID}, @BOS_Number={BosNumber}, @Size_Code={SizeCode}, @PackageDunnage={Package}, @PinLbl={PinNumber}, @PinReading={Lecture}, @PinTorque={Torque}");
                message = "Operación inválida al ejecutar la consulta.";
            }
            catch (Exception ex)
            {
                Log.Error($"Error inesperado al ejecutar la consulta: {ex.Message} \nError en metodo InsertPresetPinsMchMaster()");
                message = ex.Message;
            }

            return Result<string>.Failure(message);
        }
        public Result<string> UpdatePresetPinsMchMaster(int OrderDetailID, string FO_Number, string BosNumber, string PinYear, string PinNumber, decimal Lecture, int PalletNumber, int TruckNumber, decimal Torque)
        {
            string message = "";
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand("spu_Detail_Preset_EL", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 20;
                        cmd.Parameters.Add(new SqlParameter("@Order_Detail_ID", OrderDetailID));
                        cmd.Parameters.Add(new SqlParameter("@OF_Number", FO_Number));
                        cmd.Parameters.Add(new SqlParameter("@BOS_Number", BosNumber));
                        cmd.Parameters.Add(new SqlParameter("@Pin_Year", Convert.ToInt32(PinYear)));
                        cmd.Parameters.Add(new SqlParameter("@PinLbl", PinNumber));
                        cmd.Parameters.Add(new SqlParameter("@Pin_Reading", Lecture));
                        cmd.Parameters.Add(new SqlParameter("@Pallet_Number", PalletNumber));
                        cmd.Parameters.Add(new SqlParameter("@Truck_Number", TruckNumber));
                        cmd.Parameters.Add(new SqlParameter("@Pin_Torque", Torque));

                        int result = cmd.ExecuteNonQuery();
                        return Result<string>.Success("Exitoso");
                    }
                }
            }
            catch (SqlException ex)
            {
                Log.Error($"Error al consultar la base de datos: {ex.Message} \nError en stored procedure: spu_Detail_Preset_EL enviando parametros @Order_Detail_ID={OrderDetailID}, @OF_Number={FO_Number}, @BOS_Number={BosNumber}, @Pin_Year={PinYear}, @PinLbl={PinNumber}, @Pin_Reading={Lecture}, @Pallet_Number={PalletNumber}, @Truck_Number={TruckNumber}, @Pin_Torque={Torque}");
                message = "Ocurrio un error al consultar la base de datos";
            }
            catch (TimeoutException ex)
            {
                Log.Error($"Error de timeout al ejecutar la consulta: {ex.Message} \nError en stored procedure: spu_Detail_Preset_EL enviando parametros @Order_Detail_ID={OrderDetailID}, @OF_Number={FO_Number}, @BOS_Number={BosNumber}, @Pin_Year={PinYear}, @PinLbl={PinNumber}, @Pin_Reading={Lecture}, @Pallet_Number={PalletNumber}, @Truck_Number={TruckNumber}, @Pin_Torque={Torque}");
                message = "La consulta tardó demasiado en ejecutarse.";
            }
            catch (InvalidCastException ex)
            {
                Log.Error($"Error de conversión al ejecutar la consulta: {ex.Message} \nError en stored procedure: spu_Detail_Preset_EL enviando parametros @Order_Detail_ID={OrderDetailID}, @OF_Number={FO_Number}, @BOS_Number={BosNumber}, @Pin_Year={PinYear}, @PinLbl={PinNumber}, @Pin_Reading={Lecture}, @Pallet_Number={PalletNumber}, @Truck_Number={TruckNumber}, @Pin_Torque={Torque}");    
                message = "Error al convertir los datos de la base.";
            }
            catch (InvalidOperationException ex)
            {
                Log.Error($"Error de operación inválida al ejecutar la consulta: {ex.Message} \nError en stored procedure: spu_Detail_Preset_EL enviando parametros @Order_Detail_ID={OrderDetailID}, @OF_Number={FO_Number}, @BOS_Number={BosNumber}, @Pin_Year={PinYear}, @PinLbl={PinNumber}, @Pin_Reading={Lecture}, @Pallet_Number={PalletNumber}, @Truck_Number={TruckNumber}, @Pin_Torque={Torque}");
                message = "Operación inválida al ejecutar la consulta.";
            }
            catch (Exception ex)
            {
                Log.Error($"Error inesperado al ejecutar la consulta: {ex.Message} \nError en metodo UpdatePresetPinsMchMaster()");
                message = ex.Message;
            }

            return Result<string>.Failure(message);
        }
        public Result<ElectrodeLabel> GetDataToPrintElectrode(string FO_Number, string BosNumber)
        {
            string message = "";
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand("spr_Electrode_Label1", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 20;
                        cmd.Parameters.Add(new SqlParameter("@FO_Number", FO_Number));
                        cmd.Parameters.Add(new SqlParameter("@BOS_Number", BosNumber));

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                if (reader.Read())
                                {
                                    ElectrodeLabel label = new ElectrodeLabel()
                                    {
                                        CodeQR = reader.GetString(reader.GetOrdinal("CodeQR")),
                                        ELECTRODE_SIZE_MM = reader.GetString(reader.GetOrdinal("ELECTRODE_SIZE_MM")),
                                        ELECTRODE_SIZE_INCHES = reader.GetString(reader.GetOrdinal("ELECTRODE_SIZE_INCHES")),
                                        BOS_NUMBER = reader.GetString(reader.GetOrdinal("BOS_NUMBER")),
                                        IECNumber = reader.GetString(reader.GetOrdinal("IECNumber")),
                                        ELECTRODE_LENGTH_MM = reader.GetDouble(reader.GetOrdinal("ELECTRODE_LENGTH_MM")),
                                        ELECTRODE_LENGTH_INCHES = reader.GetDouble(reader.GetOrdinal("ELECTRODE_LENGTH_INCHES")),
                                        ELECTRODE_WEIGHT_KG = reader.GetDouble(reader.GetOrdinal("ELECTRODE_WEIGHT_KG")),
                                        ELECTRODE_WEIGHT_POUNDS = reader.GetDouble(reader.GetOrdinal("ELECTRODE_WEIGHT_POUNDS")),
                                        PIN_WEIGHT_KG = reader.GetDouble(reader.GetOrdinal("PIN_WEIGHT_KG")),
                                        PIN_WEIGHT_POUNDS = reader.GetDouble(reader.GetOrdinal("PIN_WEIGHT_POUNDS")),
                                        NET_WEIGHT_KG = reader.GetDouble(reader.GetOrdinal("NET_WEIGHT_KG")),
                                        NET_WEIGHT_POUNDS = reader.GetDouble(reader.GetOrdinal("NET_WEIGHT_POUNDS")),
                                        CodeBr = reader.GetString(reader.GetOrdinal("CodeBr"))
                                    };
                                    return Result<ElectrodeLabel>.Success(label);
                                }
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Log.Error($"Error al consultar la base de datos: {ex.Message} \nError en stored procedure: spr_Electrode_Label1 enviando parametros @FO_Number={FO_Number}, @BOS_Number={BosNumber}");
                message = "Ocurrio un error al consultar la base de datos";
            }
            catch (TimeoutException ex)
            {
                Log.Error($"Error de timeout al ejecutar la consulta: {ex.Message} \nError en stored procedure: spr_Electrode_Label1 enviando parametros @FO_Number={FO_Number}, @BOS_Number={BosNumber}");
                message = "La consulta tardó demasiado en ejecutarse.";
            }
            catch (InvalidCastException ex)
            {
                Log.Error($"Error de conversión al ejecutar la consulta: {ex.Message} \nError en stored procedure: spr_Electrode_Label1 enviando parametros @FO_Number={FO_Number}, @BOS_Number={BosNumber}");
                message = "Error al convertir los datos de la base.";
            }
            catch (InvalidOperationException ex)
            {
                Log.Error($"Error de operación inválida al ejecutar la consulta: {ex.Message} \nError en stored procedure: spr_Electrode_Label1 enviando parametros @FO_Number={FO_Number}, @BOS_Number={BosNumber}");
                message = "Operación inválida al ejecutar la consulta.";
            }
            catch (Exception ex)
            {
                Log.Error($"Error inesperado al ejecutar la consulta: {ex.Message} \nError en metodo GetDataToPrintElectrode()");
                message = ex.Message;
            }

            return Result<ElectrodeLabel>.Failure(message);
        }
        public Result<PalletLabel> GetDataToPrintPallet(int Order_ID, int Pallet_Number)
        {
            string message = "";
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand("sps_Order_Pallet_UP", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 20;
                        cmd.Parameters.Add(new SqlParameter("@Order_ID", Order_ID));
                        cmd.Parameters.Add(new SqlParameter("@Pallet_Number", Pallet_Number));

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                if (reader.Read())
                                {
                                    PalletLabel label = new PalletLabel()
                                    {
                                        PALLET_NUMBER = reader.IsDBNull(reader.GetOrdinal("PALLET_NUMBER")) ? 0 : reader.GetInt32(reader.GetOrdinal("PALLET_NUMBER")),
                                        ORDER_NUMBER = reader.IsDBNull(reader.GetOrdinal("ORDER_NUMBER")) ? "" : reader.GetString(reader.GetOrdinal("ORDER_NUMBER")),
                                        Long_Name = reader.IsDBNull(reader.GetOrdinal("Long_Name")) ? "" : reader.GetString(reader.GetOrdinal("Long_Name")),
                                        ADDRESS_1 = reader.IsDBNull(reader.GetOrdinal("ADDRESS_1")) ? "" : reader.GetString(reader.GetOrdinal("ADDRESS_1")),
                                        ADDRESS_2 = reader.IsDBNull(reader.GetOrdinal("ADDRESS_2")) ? "" : reader.GetString(reader.GetOrdinal("ADDRESS_2")),
                                        ADDRESS_3 = reader.IsDBNull(reader.GetOrdinal("ADDRESS_3")) ? "" : reader.GetString(reader.GetOrdinal("ADDRESS_3")),
                                        ADDRESS_4 = reader.IsDBNull(reader.GetOrdinal("ADDRESS_4")) ? "" : reader.GetString(reader.GetOrdinal("ADDRESS_4")),
                                        SHIP_DATE = reader.IsDBNull(reader.GetOrdinal("SHIP_DATE")) ? "" : reader.GetString(reader.GetOrdinal("SHIP_DATE")),
                                        CUSTOMER_ORDER_NUMBER = reader.IsDBNull(reader.GetOrdinal("CUSTOMER_ORDER_NUMBER")) ? "" : reader.GetString(reader.GetOrdinal("CUSTOMER_ORDER_NUMBER")),
                                        STENCIL_SEQUENCE = reader.IsDBNull(reader.GetOrdinal("STENCIL_SEQUENCE")) ? 0 : reader.GetInt32(reader.GetOrdinal("STENCIL_SEQUENCE")),
                                        STENCIL_SEQUENCE_LABEL = reader.IsDBNull(reader.GetOrdinal("STENCIL_SEQUENCE_LABEL")) ? "" : reader.GetString(reader.GetOrdinal("STENCIL_SEQUENCE_LABEL")),
                                        NET_WEIGHT = reader.IsDBNull(reader.GetOrdinal("NET_WEIGHT")) ? 0 : reader.GetDouble(reader.GetOrdinal("NET_WEIGHT")),
                                        NET_WEIGHT_LB = reader.IsDBNull(reader.GetOrdinal("NET_WEIGHT_LB")) ? 0 : reader.GetDouble(reader.GetOrdinal("NET_WEIGHT_LB")),
                                        GROSS_WEIGHT = reader.IsDBNull(reader.GetOrdinal("GROSS_WEIGHT")) ? 0 : reader.GetDouble(reader.GetOrdinal("GROSS_WEIGHT")),
                                        GROSS_WEIGHT_LB = reader.IsDBNull(reader.GetOrdinal("GROSS_WEIGHT_LB")) ? 0 : reader.GetDouble(reader.GetOrdinal("GROSS_WEIGHT_LB")),
                                        PALLET_COUNT = reader.IsDBNull(reader.GetOrdinal("PALLET_COUNT")) ? 0 : reader.GetInt32(reader.GetOrdinal("PALLET_COUNT")),
                                        PIECES_PER_PALLET = reader.IsDBNull(reader.GetOrdinal("PIECES_PER_PALLET")) ? 0 : reader.GetInt32(reader.GetOrdinal("PIECES_PER_PALLET")),
                                        PIECE_COUNT = reader.IsDBNull(reader.GetOrdinal("PIECE_COUNT")) ? 0 : reader.GetInt32   (reader.GetOrdinal("PIECE_COUNT")),
                                        COMPANY_NAME = reader.IsDBNull(reader.GetOrdinal("COMPANY_NAME")) ? "" : reader.GetString(reader.GetOrdinal("COMPANY_NAME")),
                                        COMPANY_ADDRESS = reader.IsDBNull(reader.GetOrdinal("COMPANY_ADDRESS")) ? "" : reader.GetString(reader.GetOrdinal("COMPANY_ADDRESS")),
                                        ORDER_TYPE = reader.IsDBNull(reader.GetOrdinal("ORDER_TYPE")) ? "" : reader.GetString(reader.GetOrdinal("ORDER_TYPE")),
                                        GRADE = reader.IsDBNull(reader.GetOrdinal("GRADE")) ? "" : reader.GetString(reader.GetOrdinal("GRADE")),
                                        DIAMETER_MM = reader.IsDBNull(reader.GetOrdinal("DIAMETER_MM")) ? 0 : reader.GetInt32(reader.GetOrdinal("DIAMETER_MM")),
                                        LENGTH_MM = reader.IsDBNull(reader.GetOrdinal("LENGTH_MM")) ? 0 : reader.GetInt32(reader.GetOrdinal("LENGTH_MM")),
                                        ADDITIONAL_INFO = reader.IsDBNull(reader.GetOrdinal("ADDITIONAL_INFO")) ? "" : reader.GetString(reader.GetOrdinal("ADDITIONAL_INFO")),
                                        PART_NUMBER = reader.IsDBNull(reader.GetOrdinal("PART_NUMBER")) ? "" : reader.GetString(reader.GetOrdinal("PART_NUMBER")),
                                        Grade2 = reader.IsDBNull(reader.GetOrdinal("Grade2")) ? "" : reader.GetString(reader.GetOrdinal("Grade2"))
                                    };
                                    return Result<PalletLabel>.Success(label);
                                }
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Log.Error($"Error al consultar la base de datos: {ex.Message} \nError en stored procedure: sps_Order_Pallet_UP enviando parametros @Order_ID={Order_ID}, @Pallet_Number={Pallet_Number}");
                message = "Ocurrio un error al consultar la base de datos";
            }
            catch (TimeoutException ex)
            {
                Log.Error($"Error de timeout al ejecutar la consulta: {ex.Message} \nError en stored procedure: sps_Order_Pallet_UP enviando parametros @Order_ID={Order_ID}, @Pallet_Number={Pallet_Number}");
                message = "La consulta tardó demasiado en ejecutarse.";
            }
            catch (InvalidCastException ex)
            {
                Log.Error($"Error de conversión al ejecutar la consulta: {ex.Message} \nError en stored procedure: sps_Order_Pallet_UP enviando parametros @Order_ID={Order_ID}, @Pallet_Number={Pallet_Number}");
                message = "Error al convertir los datos de la base.";
            }
            catch (InvalidOperationException ex)
            {
                Log.Error($"Error de operación inválida al ejecutar la consulta: {ex.Message} \nError en stored procedure: sps_Order_Pallet_UP enviando parametros @Order_ID={Order_ID}, @Pallet_Number={Pallet_Number}");
                message = "Operación inválida al ejecutar la consulta.";
            }
            catch (Exception ex)
            {
                Log.Error($"Error inesperado al ejecutar la consulta: {ex.Message} \nError en metodo GetDataToPrintPallet()");
                message = ex.Message;
            }

            return Result<PalletLabel>.Failure(message);
        }
        public string GetIpToPrint(string Label)
        {
            string message = "";
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand("SELECT IP FROM Printers WHERE Label = @Label", conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandTimeout = 20;
                        cmd.Parameters.Add(new SqlParameter("@Label", Label));

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                if (reader.Read())
                                {
                                    string IP = reader.GetString(reader.GetOrdinal("IP"));
                                    return IP;
                                }
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Log.Error($"Error al consultar la base de datos: {ex.Message} \nError en consulta: SELECT IP FROM Printers WHERE Label = {Label}");
                message = "Ocurrio un error al consultar la base de datos";
            }
            catch (TimeoutException ex)
            {
                Log.Error($"Error de timeout al ejecutar la consulta: {ex.Message} \nError en consulta: SELECT IP FROM Printers WHERE Label = {Label}");
                message = "La consulta tardó demasiado en ejecutarse.";
            }
            catch (InvalidCastException ex)
            {
                Log.Error($"Error de conversión al ejecutar la consulta: {ex.Message} \nError en consulta: SELECT IP FROM Printers WHERE Label = {Label}");
                message = "Error al convertir los datos de la base.";
            }
            catch (InvalidOperationException ex)
            {
                Log.Error($"Error de operación inválida al ejecutar la consulta: {ex.Message} \nError en consulta: SELECT IP FROM Printers WHERE Label = {Label}");
                message = "Operación inválida al ejecutar la consulta.";
            }
            catch (Exception ex)
            {
                Log.Error($"Error inesperado al ejecutar la consulta: {ex.Message} \nError en metodo GetIpToPrint()");
                message = ex.Message;
            }

            return message;
        }
        public Result<bool> DeleteOrderDetail(int Order_Detail_ID)
        {
            string message = "";
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand("spd_Order_Detail", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 20;
                        cmd.Parameters.Add(new SqlParameter("@Order_Detail_ID", Order_Detail_ID));

                        int result = cmd.ExecuteNonQuery();
                        return Result<bool>.Success(true);
                    }
                }
            }
            catch (SqlException ex)
            {
                Log.Error($"Error al consultar la base de datos: {ex.Message} \nError en stored procedure: spd_Order_Detail enviando parametros @Order_Detail_ID={Order_Detail_ID}");
                message = "Ocurrio un error al consultar la base de datos";
            }
            catch (TimeoutException ex)
            {
                Log.Error($"Error de timeout al ejecutar la consulta: {ex.Message} \nError en stored procedure: spd_Order_Detail enviando parametros @Order_Detail_ID={Order_Detail_ID}");
                message = "La consulta tardó demasiado en ejecutarse.";
            }
            catch (InvalidCastException ex)
            {
                Log.Error($"Error de conversión al ejecutar la consulta: {ex.Message} \nError en stored procedure: spd_Order_Detail enviando parametros @Order_Detail_ID={Order_Detail_ID}");
                message = "Error al convertir los datos de la base.";
            }
            catch (InvalidOperationException)
            {
                Log.Error($"Error de operación inválida al ejecutar la consulta: {message} \nError en stored procedure: spd_Order_Detail enviando parametros @Order_Detail_ID={Order_Detail_ID}");
                message = "Operación inválida al ejecutar la consulta.";
            }
            catch (Exception ex)
            {
                Log.Error($"Error inesperado al ejecutar la consulta: {ex.Message} \nError en metodo DeleteOrderDetail()");
                message = ex.Message;
            }

            return Result<bool>.Failure(message);
        }
        public PasswordSupervisorRes GetPwdSup()
        {
            string message = "";
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand("sps_MchPwdInspec", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 20;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                if (reader.Read())
                                {
                                    PasswordSupervisorRes password = new PasswordSupervisorRes()
                                    {
                                        Mch_Password = reader.GetString(reader.GetOrdinal("Mch_Password")),
                                        Mch_DueDate = reader.GetDateTime(reader.GetOrdinal("Mch_DueDate"))
                                    };
                                    return password;
                                }
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Log.Error($"Error al consultar la base de datos: {ex.Message} \nError en stored procedure: sps_MchPwdInspec");
                message = "Ocurrio un error al consultar la base de datos";
            }
            catch (TimeoutException ex)
            {
                Log.Error($"Error de timeout al ejecutar la consulta: {ex.Message} \nError en stored procedure: sps_MchPwdInspec");
                message = "La consulta tardó demasiado en ejecutarse.";
            }
            catch (InvalidCastException ex)
            {
                Log.Error($"Error de conversión al ejecutar la consulta: {ex.Message} \nError en stored procedure: sps_MchPwdInspec");
                message = "Error al convertir los datos de la base.";
            }
            catch (InvalidOperationException ex)
            {
                Log.Error($"Error de operación inválida al ejecutar la consulta: {ex.Message} \nError en stored procedure: sps_MchPwdInspec");
                message = "Operación inválida al ejecutar la consulta.";
            }
            catch (Exception ex)
            {
                Log.Error($"Error inesperado al ejecutar la consulta: {ex.Message} \nError en metodo GetPwdSup()");
                message = ex.Message;
            }

            return new PasswordSupervisorRes();
        }
    }
}