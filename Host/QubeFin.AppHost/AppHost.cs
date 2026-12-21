var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.QubeFin_Gateway>("qubefin-gateway");

builder.AddProject<Projects.QubeFin_Auth_Api>("qubefin-auth-api");

builder.AddProject<Projects.QubeFin_App_Api>("qubefin-app-api");

builder.AddProject<Projects.QubeFin_Finance_Api>("qubefin-finance-api");

builder.AddProject<Projects.QubeFin_Global_Api>("qubefin-global-api");

builder.AddProject<Projects.QubeFin_Hrms_Api>("qubefin-hrms-api");

builder.AddProject<Projects.QubeFin_ImportEngine_Api>("qubefin-import-engine-api");

builder.AddProject<Projects.QubeFin_Loan_Api>("qubefin-loan-api");

builder.AddProject<Projects.QubeFin_Payroll_Api>("qubefin-payroll-api");

builder.AddProject<Projects.QubeFin_Report_Api>("qubefin-report-api");

builder.AddProject<Projects.QubeFin_Tracking_Api>("qubefin-tracking-api");

builder.AddProject<Projects.QubeFin_External_Api>("qubefin-external-api");

builder.Build().Run();
