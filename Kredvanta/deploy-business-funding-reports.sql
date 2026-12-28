BEGIN TRANSACTION;
IF NOT EXISTS (
	SELECT * FROM [__EFMigrationsHistory]
	WHERE [MigrationId] = N'20261214074945_AddBusinessFundingReports'
)
BEGIN
	CREATE TABLE [BusinessFundingReports] (
		[Id] uniqueidentifier NOT NULL,
		[OwnerUserId] nvarchar(450) NOT NULL,
		[BusinessName] nvarchar(150) NOT NULL,
		[MpesaPhoneNumber] nvarchar(12) NOT NULL,
		[CashAvailable] decimal(18,2) NOT NULL,
		[InventoryValue] decimal(18,2) NOT NULL,
		[ReceivablesValue] decimal(18,2) NOT NULL,
		[EquipmentValue] decimal(18,2) NOT NULL,
		[CurrentPayables] decimal(18,2) NOT NULL,
		[ExistingLoans] decimal(18,2) NOT NULL,
		[StartupCosts] decimal(18,2) NOT NULL,
		[MonthlyOperatingCosts] decimal(18,2) NOT NULL,
		[OperatingReserveMonths] int NOT NULL,
		[OwnerContribution] decimal(18,2) NOT NULL,
		[FeeAmount] decimal(18,2) NOT NULL,
		[PaymentStatus] nvarchar(20) NOT NULL,
		[CheckoutRequestId] nvarchar(100) NULL,
		[MerchantRequestId] nvarchar(100) NULL,
		[MpesaReceiptNumber] nvarchar(30) NULL,
		[PaymentResult] nvarchar(500) NULL,
		[PaymentStartedAt] datetime2 NOT NULL,
		[PaidAt] datetime2 NULL,
		[CreatedAt] datetime2 NOT NULL,
		[UpdatedAt] datetime2 NULL,
		CONSTRAINT [PK_BusinessFundingReports] PRIMARY KEY ([Id]),
		CONSTRAINT [FK_BusinessFundingReports_AspNetUsers_OwnerUserId] FOREIGN KEY ([OwnerUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
	);
END;

IF NOT EXISTS (
	SELECT * FROM [__EFMigrationsHistory]
	WHERE [MigrationId] = N'20261214074945_AddBusinessFundingReports'
)
BEGIN
	EXEC(N'CREATE UNIQUE INDEX [IX_BusinessFundingReports_CheckoutRequestId] ON [BusinessFundingReports] ([CheckoutRequestId]) WHERE [CheckoutRequestId] IS NOT NULL');
END;

IF NOT EXISTS (
	SELECT * FROM [__EFMigrationsHistory]
	WHERE [MigrationId] = N'20261214074945_AddBusinessFundingReports'
)
BEGIN
	CREATE INDEX [IX_BusinessFundingReports_OwnerUserId_CreatedAt] ON [BusinessFundingReports] ([OwnerUserId], [CreatedAt]);
END;

IF NOT EXISTS (
	SELECT * FROM [__EFMigrationsHistory]
	WHERE [MigrationId] = N'20261214074945_AddBusinessFundingReports'
)
BEGIN
	INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
	VALUES (N'20261214074945_AddBusinessFundingReports', N'10.0.14');
END;

COMMIT;
GO
