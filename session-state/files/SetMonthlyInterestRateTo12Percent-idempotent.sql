IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] nvarchar(450) NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(128) NOT NULL,
        [ProviderKey] nvarchar(128) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(128) NOT NULL,
        [Name] nvarchar(128) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'00000000000000_CreateIdentitySchema'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'00000000000000_CreateIdentitySchema', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    DECLARE @var nvarchar(max);
    SELECT @var = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUserTokens]') AND [c].[name] = N'Name');
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [AspNetUserTokens] DROP CONSTRAINT ' + @var + ';');
    ALTER TABLE [AspNetUserTokens] ALTER COLUMN [Name] nvarchar(450) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    DECLARE @var1 nvarchar(max);
    SELECT @var1 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUserTokens]') AND [c].[name] = N'LoginProvider');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [AspNetUserTokens] DROP CONSTRAINT ' + @var1 + ';');
    ALTER TABLE [AspNetUserTokens] ALTER COLUMN [LoginProvider] nvarchar(450) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [CreatedAt] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [FirstName] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [IsActive] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [LastLoginAt] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [LastName] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    DECLARE @var2 nvarchar(max);
    SELECT @var2 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUserLogins]') AND [c].[name] = N'ProviderKey');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [AspNetUserLogins] DROP CONSTRAINT ' + @var2 + ';');
    ALTER TABLE [AspNetUserLogins] ALTER COLUMN [ProviderKey] nvarchar(450) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    DECLARE @var3 nvarchar(max);
    SELECT @var3 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUserLogins]') AND [c].[name] = N'LoginProvider');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [AspNetUserLogins] DROP CONSTRAINT ' + @var3 + ';');
    ALTER TABLE [AspNetUserLogins] ALTER COLUMN [LoginProvider] nvarchar(450) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE TABLE [AuditLogs] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] nvarchar(450) NULL,
        [Action] nvarchar(150) NOT NULL,
        [EntityName] nvarchar(150) NOT NULL,
        [EntityId] nvarchar(100) NULL,
        [Description] nvarchar(max) NULL,
        [ChangesJson] nvarchar(max) NULL,
        [IpAddress] nvarchar(50) NULL,
        [UserAgent] nvarchar(500) NULL,
        [ActionDate] datetime2 NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_AuditLogs] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AuditLogs_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE SET NULL
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE TABLE [Borrowers] (
        [Id] uniqueidentifier NOT NULL,
        [ApplicationUserId] nvarchar(450) NULL,
        [BorrowerNumber] nvarchar(30) NOT NULL,
        [FirstName] nvarchar(100) NOT NULL,
        [MiddleName] nvarchar(100) NULL,
        [LastName] nvarchar(100) NOT NULL,
        [DateOfBirth] date NOT NULL,
        [Gender] int NOT NULL,
        [NationalIdNumber] nvarchar(30) NOT NULL,
        [PhoneNumber] nvarchar(20) NOT NULL,
        [AlternativePhoneNumber] nvarchar(max) NULL,
        [Email] nvarchar(150) NULL,
        [County] nvarchar(100) NOT NULL,
        [SubCounty] nvarchar(max) NULL,
        [PhysicalAddress] nvarchar(max) NULL,
        [EmploymentType] int NOT NULL,
        [EmployerOrBusinessName] nvarchar(max) NULL,
        [MonthlyIncome] decimal(18,2) NULL,
        [KycStatus] int NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Borrowers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Borrowers_AspNetUsers_ApplicationUserId] FOREIGN KEY ([ApplicationUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE SET NULL
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE TABLE [Guarantors] (
        [Id] uniqueidentifier NOT NULL,
        [FirstName] nvarchar(100) NOT NULL,
        [LastName] nvarchar(100) NOT NULL,
        [NationalIdNumber] nvarchar(30) NOT NULL,
        [PhoneNumber] nvarchar(20) NOT NULL,
        [Email] nvarchar(150) NULL,
        [Occupation] nvarchar(max) NULL,
        [PhysicalAddress] nvarchar(max) NULL,
        [RelationshipToBorrower] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Guarantors] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE TABLE [LoanProducts] (
        [Id] uniqueidentifier NOT NULL,
        [ProductCode] nvarchar(30) NOT NULL,
        [ProductName] nvarchar(150) NOT NULL,
        [Description] nvarchar(max) NULL,
        [MinimumAmount] decimal(18,2) NOT NULL,
        [MaximumAmount] decimal(18,2) NOT NULL,
        [AnnualInterestRate] decimal(9,4) NOT NULL,
        [InterestMethod] int NOT NULL,
        [RepaymentFrequency] int NOT NULL,
        [MinimumTermPeriods] int NOT NULL,
        [MaximumTermPeriods] int NOT NULL,
        [ProcessingFeePercentage] decimal(9,4) NOT NULL,
        [ProcessingFeeFixed] decimal(18,2) NOT NULL,
        [GracePeriodDays] int NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_LoanProducts] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_LoanProduct_AmountRange] CHECK ([MinimumAmount] >= 0 AND [MaximumAmount] >= [MinimumAmount]),
        CONSTRAINT [CK_LoanProduct_InterestRate] CHECK ([AnnualInterestRate] >= 0),
        CONSTRAINT [CK_LoanProduct_Term] CHECK ([MinimumTermPeriods] > 0 AND [MaximumTermPeriods] >= [MinimumTermPeriods])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE TABLE [Notifications] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] nvarchar(450) NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Message] nvarchar(2000) NOT NULL,
        [Type] int NOT NULL,
        [RelatedEntityId] nvarchar(max) NULL,
        [IsRead] bit NOT NULL,
        [ReadAt] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Notifications_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE TABLE [LoanApplications] (
        [Id] uniqueidentifier NOT NULL,
        [ApplicationNumber] nvarchar(40) NOT NULL,
        [BorrowerId] uniqueidentifier NOT NULL,
        [LoanProductId] uniqueidentifier NOT NULL,
        [RequestedAmount] decimal(18,2) NOT NULL,
        [RequestedTermPeriods] int NOT NULL,
        [LoanPurpose] nvarchar(1000) NOT NULL,
        [Status] int NOT NULL,
        [AssignedOfficerId] nvarchar(450) NULL,
        [SubmittedAt] datetime2 NULL,
        [DecisionAt] datetime2 NULL,
        [CancellationReason] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_LoanApplications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LoanApplications_AspNetUsers_AssignedOfficerId] FOREIGN KEY ([AssignedOfficerId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_LoanApplications_Borrowers_BorrowerId] FOREIGN KEY ([BorrowerId]) REFERENCES [Borrowers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LoanApplications_LoanProducts_LoanProductId] FOREIGN KEY ([LoanProductId]) REFERENCES [LoanProducts] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE TABLE [LoanProductRequiredDocuments] (
        [Id] uniqueidentifier NOT NULL,
        [LoanProductId] uniqueidentifier NOT NULL,
        [DocumentName] nvarchar(150) NOT NULL,
        [Description] nvarchar(max) NULL,
        [IsMandatory] bit NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_LoanProductRequiredDocuments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LoanProductRequiredDocuments_LoanProducts_LoanProductId] FOREIGN KEY ([LoanProductId]) REFERENCES [LoanProducts] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE TABLE [CreditAssessments] (
        [Id] uniqueidentifier NOT NULL,
        [LoanApplicationId] uniqueidentifier NOT NULL,
        [AssessedByUserId] nvarchar(450) NOT NULL,
        [MonthlyIncome] decimal(18,2) NOT NULL,
        [MonthlyExpenses] decimal(18,2) NOT NULL,
        [ExistingMonthlyLoanPayments] decimal(18,2) NOT NULL,
        [OtherMonthlyObligations] decimal(18,2) NOT NULL,
        [DisposableIncome] decimal(18,2) NOT NULL,
        [ProposedMonthlyInstallment] decimal(18,2) NOT NULL,
        [DebtServiceRatio] decimal(9,4) NOT NULL,
        [Recommendation] int NOT NULL,
        [AssessmentNotes] nvarchar(max) NULL,
        [AssessmentDate] datetime2 NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_CreditAssessments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CreditAssessments_AspNetUsers_AssessedByUserId] FOREIGN KEY ([AssessedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CreditAssessments_LoanApplications_LoanApplicationId] FOREIGN KEY ([LoanApplicationId]) REFERENCES [LoanApplications] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE TABLE [LoanApplicationGuarantors] (
        [Id] uniqueidentifier NOT NULL,
        [LoanApplicationId] uniqueidentifier NOT NULL,
        [GuarantorId] uniqueidentifier NOT NULL,
        [GuaranteedAmount] decimal(18,2) NULL,
        [HasAcceptedGuarantee] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_LoanApplicationGuarantors] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LoanApplicationGuarantors_Guarantors_GuarantorId] FOREIGN KEY ([GuarantorId]) REFERENCES [Guarantors] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LoanApplicationGuarantors_LoanApplications_LoanApplicationId] FOREIGN KEY ([LoanApplicationId]) REFERENCES [LoanApplications] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE TABLE [LoanApprovals] (
        [Id] uniqueidentifier NOT NULL,
        [LoanApplicationId] uniqueidentifier NOT NULL,
        [ReviewedByUserId] nvarchar(450) NOT NULL,
        [ApprovalLevel] int NOT NULL,
        [Decision] int NOT NULL,
        [Comments] nvarchar(max) NULL,
        [DecisionDate] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_LoanApprovals] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LoanApprovals_AspNetUsers_ReviewedByUserId] FOREIGN KEY ([ReviewedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LoanApprovals_LoanApplications_LoanApplicationId] FOREIGN KEY ([LoanApplicationId]) REFERENCES [LoanApplications] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE TABLE [Loans] (
        [Id] uniqueidentifier NOT NULL,
        [LoanNumber] nvarchar(40) NOT NULL,
        [LoanApplicationId] uniqueidentifier NOT NULL,
        [BorrowerId] uniqueidentifier NOT NULL,
        [ProductNameSnapshot] nvarchar(150) NOT NULL,
        [ProductCodeSnapshot] nvarchar(30) NOT NULL,
        [PrincipalAmount] decimal(18,2) NOT NULL,
        [AnnualInterestRate] decimal(9,4) NOT NULL,
        [InterestMethod] int NOT NULL,
        [RepaymentFrequency] int NOT NULL,
        [NumberOfInstallments] int NOT NULL,
        [TotalInterest] decimal(18,2) NOT NULL,
        [ProcessingFee] decimal(18,2) NOT NULL,
        [TotalRepayable] decimal(18,2) NOT NULL,
        [OutstandingBalance] decimal(18,2) NOT NULL,
        [CurrencyCode] nvarchar(3) NOT NULL,
        [Status] int NOT NULL,
        [DisbursementDate] date NULL,
        [StartDate] date NULL,
        [MaturityDate] date NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Loans] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Loan_FinancialAmounts] CHECK ([PrincipalAmount] >= 0 AND [OutstandingBalance] >= 0 AND [TotalRepayable] >= 0),
        CONSTRAINT [FK_Loans_Borrowers_BorrowerId] FOREIGN KEY ([BorrowerId]) REFERENCES [Borrowers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Loans_LoanApplications_LoanApplicationId] FOREIGN KEY ([LoanApplicationId]) REFERENCES [LoanApplications] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE TABLE [LoanApplicationDocuments] (
        [Id] uniqueidentifier NOT NULL,
        [LoanApplicationId] uniqueidentifier NOT NULL,
        [LoanProductRequiredDocumentId] uniqueidentifier NULL,
        [OriginalFileName] nvarchar(255) NOT NULL,
        [StorageKey] nvarchar(500) NOT NULL,
        [ContentType] nvarchar(150) NOT NULL,
        [FileExtension] nvarchar(20) NOT NULL,
        [FileSizeBytes] bigint NOT NULL,
        [UploadedByUserId] nvarchar(450) NOT NULL,
        [ReviewStatus] int NOT NULL,
        [ReviewComments] nvarchar(max) NULL,
        [ReviewedByUserId] nvarchar(450) NULL,
        [ReviewedAt] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_LoanApplicationDocuments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LoanApplicationDocuments_AspNetUsers_ReviewedByUserId] FOREIGN KEY ([ReviewedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_LoanApplicationDocuments_AspNetUsers_UploadedByUserId] FOREIGN KEY ([UploadedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LoanApplicationDocuments_LoanApplications_LoanApplicationId] FOREIGN KEY ([LoanApplicationId]) REFERENCES [LoanApplications] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LoanApplicationDocuments_LoanProductRequiredDocuments_LoanProductRequiredDocumentId] FOREIGN KEY ([LoanProductRequiredDocumentId]) REFERENCES [LoanProductRequiredDocuments] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE TABLE [LoanDisbursements] (
        [Id] uniqueidentifier NOT NULL,
        [LoanId] uniqueidentifier NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [Method] int NOT NULL,
        [Status] int NOT NULL,
        [TransactionReference] nvarchar(100) NULL,
        [RecipientAccount] nvarchar(100) NULL,
        [ProcessedByUserId] nvarchar(450) NOT NULL,
        [DisbursedAt] datetime2 NULL,
        [Notes] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_LoanDisbursements] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LoanDisbursements_AspNetUsers_ProcessedByUserId] FOREIGN KEY ([ProcessedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LoanDisbursements_Loans_LoanId] FOREIGN KEY ([LoanId]) REFERENCES [Loans] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE TABLE [Repayments] (
        [Id] uniqueidentifier NOT NULL,
        [ReceiptNumber] nvarchar(40) NOT NULL,
        [LoanId] uniqueidentifier NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [Method] int NOT NULL,
        [Status] int NOT NULL,
        [TransactionReference] nvarchar(100) NULL,
        [ExternalTransactionId] nvarchar(100) NULL,
        [PayerPhoneNumber] nvarchar(20) NULL,
        [ReceivedByUserId] nvarchar(450) NOT NULL,
        [ReceivedAt] datetime2 NOT NULL,
        [ConfirmedAt] datetime2 NULL,
        [Notes] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Repayments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Repayments_AspNetUsers_ReceivedByUserId] FOREIGN KEY ([ReceivedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Repayments_Loans_LoanId] FOREIGN KEY ([LoanId]) REFERENCES [Loans] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE TABLE [RepaymentSchedules] (
        [Id] uniqueidentifier NOT NULL,
        [LoanId] uniqueidentifier NOT NULL,
        [InstallmentNumber] int NOT NULL,
        [DueDate] date NOT NULL,
        [PrincipalDue] decimal(18,2) NOT NULL,
        [InterestDue] decimal(18,2) NOT NULL,
        [FeesDue] decimal(18,2) NOT NULL,
        [TotalDue] decimal(18,2) NOT NULL,
        [AmountPaid] decimal(18,2) NOT NULL,
        [Status] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_RepaymentSchedules] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RepaymentSchedules_Loans_LoanId] FOREIGN KEY ([LoanId]) REFERENCES [Loans] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE TABLE [RepaymentAllocations] (
        [Id] uniqueidentifier NOT NULL,
        [RepaymentId] uniqueidentifier NOT NULL,
        [RepaymentScheduleId] uniqueidentifier NOT NULL,
        [PrincipalAmount] decimal(18,2) NOT NULL,
        [InterestAmount] decimal(18,2) NOT NULL,
        [FeesAmount] decimal(18,2) NOT NULL,
        [AllocatedAmount] decimal(18,2) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_RepaymentAllocations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RepaymentAllocations_RepaymentSchedules_RepaymentScheduleId] FOREIGN KEY ([RepaymentScheduleId]) REFERENCES [RepaymentSchedules] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_RepaymentAllocations_Repayments_RepaymentId] FOREIGN KEY ([RepaymentId]) REFERENCES [Repayments] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AuditLogs_ActionDate] ON [AuditLogs] ([ActionDate]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AuditLogs_UserId] ON [AuditLogs] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Borrowers_ApplicationUserId] ON [Borrowers] ([ApplicationUserId]) WHERE [ApplicationUserId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Borrowers_BorrowerNumber] ON [Borrowers] ([BorrowerNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Borrowers_NationalIdNumber] ON [Borrowers] ([NationalIdNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Borrowers_PhoneNumber] ON [Borrowers] ([PhoneNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreditAssessments_AssessedByUserId] ON [CreditAssessments] ([AssessedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreditAssessments_LoanApplicationId] ON [CreditAssessments] ([LoanApplicationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LoanApplicationDocuments_LoanApplicationId] ON [LoanApplicationDocuments] ([LoanApplicationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LoanApplicationDocuments_LoanProductRequiredDocumentId] ON [LoanApplicationDocuments] ([LoanProductRequiredDocumentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LoanApplicationDocuments_ReviewedByUserId] ON [LoanApplicationDocuments] ([ReviewedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LoanApplicationDocuments_UploadedByUserId] ON [LoanApplicationDocuments] ([UploadedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LoanApplicationGuarantors_GuarantorId] ON [LoanApplicationGuarantors] ([GuarantorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_LoanApplicationGuarantors_LoanApplicationId_GuarantorId] ON [LoanApplicationGuarantors] ([LoanApplicationId], [GuarantorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_LoanApplications_ApplicationNumber] ON [LoanApplications] ([ApplicationNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LoanApplications_AssignedOfficerId] ON [LoanApplications] ([AssignedOfficerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LoanApplications_BorrowerId_Status] ON [LoanApplications] ([BorrowerId], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LoanApplications_LoanProductId] ON [LoanApplications] ([LoanProductId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LoanApprovals_LoanApplicationId_ApprovalLevel] ON [LoanApprovals] ([LoanApplicationId], [ApprovalLevel]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LoanApprovals_ReviewedByUserId] ON [LoanApprovals] ([ReviewedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LoanDisbursements_LoanId] ON [LoanDisbursements] ([LoanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LoanDisbursements_ProcessedByUserId] ON [LoanDisbursements] ([ProcessedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LoanProductRequiredDocuments_LoanProductId] ON [LoanProductRequiredDocuments] ([LoanProductId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_LoanProducts_ProductCode] ON [LoanProducts] ([ProductCode]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Loans_BorrowerId] ON [Loans] ([BorrowerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Loans_LoanApplicationId] ON [Loans] ([LoanApplicationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Loans_LoanNumber] ON [Loans] ([LoanNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Notifications_UserId_IsRead] ON [Notifications] ([UserId], [IsRead]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RepaymentAllocations_RepaymentId_RepaymentScheduleId] ON [RepaymentAllocations] ([RepaymentId], [RepaymentScheduleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RepaymentAllocations_RepaymentScheduleId] ON [RepaymentAllocations] ([RepaymentScheduleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Repayments_ExternalTransactionId] ON [Repayments] ([ExternalTransactionId]) WHERE [ExternalTransactionId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Repayments_LoanId] ON [Repayments] ([LoanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Repayments_ReceiptNumber] ON [Repayments] ([ReceiptNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Repayments_ReceivedByUserId] ON [Repayments] ([ReceivedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RepaymentSchedules_LoanId_InstallmentNumber] ON [RepaymentSchedules] ([LoanId], [InstallmentNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261104101648_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261104101648_InitialCreate', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105093227_AddBorrowerVerificationDocuments'
)
BEGIN
    CREATE TABLE [BorrowerVerificationDocuments] (
        [Id] uniqueidentifier NOT NULL,
        [BorrowerId] uniqueidentifier NOT NULL,
        [DocumentType] nvarchar(100) NOT NULL,
        [OriginalFileName] nvarchar(255) NOT NULL,
        [StorageKey] nvarchar(255) NOT NULL,
        [ContentType] nvarchar(150) NOT NULL,
        [FileExtension] nvarchar(20) NOT NULL,
        [FileSizeBytes] bigint NOT NULL,
        [UploadedByUserId] nvarchar(450) NOT NULL,
        [ReviewStatus] int NOT NULL,
        [ReviewComments] nvarchar(1000) NULL,
        [ReviewedAt] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_BorrowerVerificationDocuments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BorrowerVerificationDocuments_Borrowers_BorrowerId] FOREIGN KEY ([BorrowerId]) REFERENCES [Borrowers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105093227_AddBorrowerVerificationDocuments'
)
BEGIN
    CREATE INDEX [IX_BorrowerVerificationDocuments_BorrowerId_DocumentType] ON [BorrowerVerificationDocuments] ([BorrowerId], [DocumentType]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261105093227_AddBorrowerVerificationDocuments'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261105093227_AddBorrowerVerificationDocuments', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106104047_AddLoanApplicationStatusHistory'
)
BEGIN
    CREATE TABLE [LoanApplicationStatusHistories] (
        [Id] uniqueidentifier NOT NULL,
        [LoanApplicationId] uniqueidentifier NOT NULL,
        [PreviousStatus] int NULL,
        [NewStatus] int NOT NULL,
        [ChangedAt] datetime2 NOT NULL,
        [ChangedByUserId] nvarchar(450) NULL,
        [Notes] nvarchar(2000) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_LoanApplicationStatusHistories] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LoanApplicationStatusHistories_AspNetUsers_ChangedByUserId] FOREIGN KEY ([ChangedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_LoanApplicationStatusHistories_LoanApplications_LoanApplicationId] FOREIGN KEY ([LoanApplicationId]) REFERENCES [LoanApplications] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106104047_AddLoanApplicationStatusHistory'
)
BEGIN
    CREATE INDEX [IX_LoanApplicationStatusHistories_ChangedByUserId] ON [LoanApplicationStatusHistories] ([ChangedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106104047_AddLoanApplicationStatusHistory'
)
BEGIN
    CREATE INDEX [IX_LoanApplicationStatusHistories_LoanApplicationId_ChangedAt] ON [LoanApplicationStatusHistories] ([LoanApplicationId], [ChangedAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261106104047_AddLoanApplicationStatusHistory'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261106104047_AddLoanApplicationStatusHistory', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261107170021_AddLoanProductCatalogueFields'
)
BEGIN
    DROP INDEX [IX_LoanApplicationStatusHistories_LoanApplicationId_ChangedAt] ON [LoanApplicationStatusHistories];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261107170021_AddLoanProductCatalogueFields'
)
BEGIN
    ALTER TABLE [LoanProducts] ADD [Category] nvarchar(100) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261107170021_AddLoanProductCatalogueFields'
)
BEGIN
    ALTER TABLE [LoanProducts] ADD [ImageUrl] nvarchar(500) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261107170021_AddLoanProductCatalogueFields'
)
BEGIN
    ALTER TABLE [LoanProducts] ADD [IsAvailableForNewApplications] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261107170021_AddLoanProductCatalogueFields'
)
BEGIN
    CREATE INDEX [IX_LoanApplicationStatusHistories_LoanApplicationId_CreatedAt] ON [LoanApplicationStatusHistories] ([LoanApplicationId], [CreatedAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261107170021_AddLoanProductCatalogueFields'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261107170021_AddLoanProductCatalogueFields', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261107171355_AddLoanProductApplicationAvailability'
)
BEGIN
    ALTER TABLE [LoanProducts] ADD [IsAvailableForApplication] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261107171355_AddLoanProductApplicationAvailability'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261107171355_AddLoanProductApplicationAvailability', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261107175823_EnforceBorrowerUniqueness'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261107175823_EnforceBorrowerUniqueness', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109211313_AddBorrowerEmploymentProfile'
)
BEGIN
    DECLARE @var4 nvarchar(max);
    SELECT @var4 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[LoanProducts]') AND [c].[name] = N'IsAvailableForNewApplications');
    IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [LoanProducts] DROP CONSTRAINT ' + @var4 + ';');
    ALTER TABLE [LoanProducts] DROP COLUMN [IsAvailableForNewApplications];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109211313_AddBorrowerEmploymentProfile'
)
BEGIN
    DECLARE @var5 nvarchar(max);
    SELECT @var5 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[LoanProductRequiredDocuments]') AND [c].[name] = N'Description');
    IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [LoanProductRequiredDocuments] DROP CONSTRAINT ' + @var5 + ';');
    ALTER TABLE [LoanProductRequiredDocuments] ALTER COLUMN [Description] nvarchar(500) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109211313_AddBorrowerEmploymentProfile'
)
BEGIN
    ALTER TABLE [LoanProductRequiredDocuments] ADD [RequiredPeriodMonths] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109211313_AddBorrowerEmploymentProfile'
)
BEGIN
    DECLARE @var6 nvarchar(max);
    SELECT @var6 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Borrowers]') AND [c].[name] = N'EmployerOrBusinessName');
    IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [Borrowers] DROP CONSTRAINT ' + @var6 + ';');
    ALTER TABLE [Borrowers] ALTER COLUMN [EmployerOrBusinessName] nvarchar(200) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109211313_AddBorrowerEmploymentProfile'
)
BEGIN
    ALTER TABLE [Borrowers] ADD [EmployerAddress] nvarchar(300) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109211313_AddBorrowerEmploymentProfile'
)
BEGIN
    ALTER TABLE [Borrowers] ADD [EmployerContactPerson] nvarchar(150) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109211313_AddBorrowerEmploymentProfile'
)
BEGIN
    ALTER TABLE [Borrowers] ADD [EmployerEmail] nvarchar(150) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109211313_AddBorrowerEmploymentProfile'
)
BEGIN
    ALTER TABLE [Borrowers] ADD [EmployerPhoneNumber] nvarchar(20) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109211313_AddBorrowerEmploymentProfile'
)
BEGIN
    ALTER TABLE [Borrowers] ADD [EmploymentContractType] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109211313_AddBorrowerEmploymentProfile'
)
BEGIN
    ALTER TABLE [Borrowers] ADD [EmploymentEndDate] date NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109211313_AddBorrowerEmploymentProfile'
)
BEGIN
    ALTER TABLE [Borrowers] ADD [EmploymentStartDate] date NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109211313_AddBorrowerEmploymentProfile'
)
BEGIN
    ALTER TABLE [Borrowers] ADD [GrossMonthlySalary] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109211313_AddBorrowerEmploymentProfile'
)
BEGIN
    ALTER TABLE [Borrowers] ADD [JobTitle] nvarchar(150) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109211313_AddBorrowerEmploymentProfile'
)
BEGIN
    ALTER TABLE [Borrowers] ADD [NetMonthlySalary] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109211313_AddBorrowerEmploymentProfile'
)
BEGIN
    ALTER TABLE [Borrowers] ADD [PayrollFrequency] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109211313_AddBorrowerEmploymentProfile'
)
BEGIN
    ALTER TABLE [Borrowers] ADD [ProbationEndDate] date NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109211313_AddBorrowerEmploymentProfile'
)
BEGIN
    EXEC(N'ALTER TABLE [LoanProductRequiredDocuments] ADD CONSTRAINT [CK_LoanProductRequiredDocument_Period] CHECK ([RequiredPeriodMonths] IS NULL OR [RequiredPeriodMonths] > 0)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109211313_AddBorrowerEmploymentProfile'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261109211313_AddBorrowerEmploymentProfile', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112094627_AddBorrowerProfileOnboardingFields'
)
BEGIN
    DROP INDEX [IX_Borrowers_NationalIdNumber] ON [Borrowers];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112094627_AddBorrowerProfileOnboardingFields'
)
BEGIN
    DECLARE @var7 nvarchar(max);
    SELECT @var7 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Borrowers]') AND [c].[name] = N'SubCounty');
    IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [Borrowers] DROP CONSTRAINT ' + @var7 + ';');
    ALTER TABLE [Borrowers] ALTER COLUMN [SubCounty] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112094627_AddBorrowerProfileOnboardingFields'
)
BEGIN
    DECLARE @var8 nvarchar(max);
    SELECT @var8 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Borrowers]') AND [c].[name] = N'PhysicalAddress');
    IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [Borrowers] DROP CONSTRAINT ' + @var8 + ';');
    ALTER TABLE [Borrowers] ALTER COLUMN [PhysicalAddress] nvarchar(250) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112094627_AddBorrowerProfileOnboardingFields'
)
BEGIN
    DECLARE @var9 nvarchar(max);
    SELECT @var9 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Borrowers]') AND [c].[name] = N'Gender');
    IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [Borrowers] DROP CONSTRAINT ' + @var9 + ';');
    ALTER TABLE [Borrowers] ALTER COLUMN [Gender] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112094627_AddBorrowerProfileOnboardingFields'
)
BEGIN
    DECLARE @var10 nvarchar(max);
    SELECT @var10 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Borrowers]') AND [c].[name] = N'AlternativePhoneNumber');
    IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [Borrowers] DROP CONSTRAINT ' + @var10 + ';');
    ALTER TABLE [Borrowers] ALTER COLUMN [AlternativePhoneNumber] nvarchar(20) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112094627_AddBorrowerProfileOnboardingFields'
)
BEGIN
    ALTER TABLE [Borrowers] ADD [BusinessYearsInOperation] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112094627_AddBorrowerProfileOnboardingFields'
)
BEGIN
    ALTER TABLE [Borrowers] ADD [EmploymentStatus] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112094627_AddBorrowerProfileOnboardingFields'
)
BEGIN
    ALTER TABLE [Borrowers] ADD [EstateOrVillage] nvarchar(150) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112094627_AddBorrowerProfileOnboardingFields'
)
BEGIN
    ALTER TABLE [Borrowers] ADD [IdentificationType] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112094627_AddBorrowerProfileOnboardingFields'
)
BEGIN
    ALTER TABLE [Borrowers] ADD [Industry] nvarchar(150) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112094627_AddBorrowerProfileOnboardingFields'
)
BEGIN
    ALTER TABLE [Borrowers] ADD [IsProfileComplete] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112094627_AddBorrowerProfileOnboardingFields'
)
BEGIN
    ALTER TABLE [Borrowers] ADD [Occupation] nvarchar(150) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112094627_AddBorrowerProfileOnboardingFields'
)
BEGIN
    ALTER TABLE [Borrowers] ADD [OtherIncomeSource] nvarchar(200) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112094627_AddBorrowerProfileOnboardingFields'
)
BEGIN
    ALTER TABLE [Borrowers] ADD [OtherMonthlyIncome] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112094627_AddBorrowerProfileOnboardingFields'
)
BEGIN
    ALTER TABLE [Borrowers] ADD [ProfileCompletedAt] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112094627_AddBorrowerProfileOnboardingFields'
)
BEGIN
    ALTER TABLE [Borrowers] ADD [ProfileCompletionStep] int NOT NULL DEFAULT 1;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112094627_AddBorrowerProfileOnboardingFields'
)
BEGIN
    ALTER TABLE [Borrowers] ADD [ResidenceType] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112094627_AddBorrowerProfileOnboardingFields'
)
BEGIN
    ALTER TABLE [Borrowers] ADD [Ward] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112094627_AddBorrowerProfileOnboardingFields'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Borrowers_IdentificationType_NationalIdNumber] ON [Borrowers] ([IdentificationType], [NationalIdNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112094627_AddBorrowerProfileOnboardingFields'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261112094627_AddBorrowerProfileOnboardingFields', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    ALTER TABLE [BorrowerVerificationDocuments] DROP CONSTRAINT [FK_BorrowerVerificationDocuments_Borrowers_BorrowerId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    ALTER TABLE [LoanApplicationDocuments] DROP CONSTRAINT [FK_LoanApplicationDocuments_AspNetUsers_ReviewedByUserId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    ALTER TABLE [LoanApplicationStatusHistories] DROP CONSTRAINT [FK_LoanApplicationStatusHistories_AspNetUsers_ChangedByUserId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    ALTER TABLE [Notifications] DROP CONSTRAINT [FK_Notifications_AspNetUsers_UserId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    DROP INDEX [IX_Repayments_ExternalTransactionId] ON [Repayments];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    DROP INDEX [IX_RepaymentAllocations_RepaymentId_RepaymentScheduleId] ON [RepaymentAllocations];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    DROP INDEX [IX_Notifications_UserId_IsRead] ON [Notifications];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    ALTER TABLE [Loans] DROP CONSTRAINT [CK_Loan_FinancialAmounts];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    ALTER TABLE [LoanProductRequiredDocuments] DROP CONSTRAINT [CK_LoanProductRequiredDocument_Period];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    DROP INDEX [IX_LoanApplicationStatusHistories_LoanApplicationId_CreatedAt] ON [LoanApplicationStatusHistories];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    DROP INDEX [IX_LoanApplicationDocuments_LoanApplicationId] ON [LoanApplicationDocuments];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    DROP INDEX [IX_BorrowerVerificationDocuments_BorrowerId_DocumentType] ON [BorrowerVerificationDocuments];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    DROP INDEX [IX_AuditLogs_ActionDate] ON [AuditLogs];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    DROP INDEX [IX_Repayments_ReceiptNumber] ON [Repayments];
    DECLARE @var11 nvarchar(max);
    SELECT @var11 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Repayments]') AND [c].[name] = N'ReceiptNumber');
    IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [Repayments] DROP CONSTRAINT ' + @var11 + ';');
    ALTER TABLE [Repayments] ALTER COLUMN [ReceiptNumber] nvarchar(50) NOT NULL;
    CREATE UNIQUE INDEX [IX_Repayments_ReceiptNumber] ON [Repayments] ([ReceiptNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    DECLARE @var12 nvarchar(max);
    SELECT @var12 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Notifications]') AND [c].[name] = N'RelatedEntityId');
    IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [Notifications] DROP CONSTRAINT ' + @var12 + ';');
    ALTER TABLE [Notifications] ALTER COLUMN [RelatedEntityId] nvarchar(200) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    ALTER TABLE [Loans] ADD [RowVersion] rowversion NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    ALTER TABLE [LoanDisbursements] ADD [RowVersion] rowversion NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    DECLARE @var13 nvarchar(max);
    SELECT @var13 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[LoanApplications]') AND [c].[name] = N'CancellationReason');
    IF @var13 IS NOT NULL EXEC(N'ALTER TABLE [LoanApplications] DROP CONSTRAINT ' + @var13 + ';');
    ALTER TABLE [LoanApplications] ALTER COLUMN [CancellationReason] nvarchar(2000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    ALTER TABLE [LoanApplications] ADD [RowVersion] rowversion NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    DECLARE @var14 nvarchar(max);
    SELECT @var14 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[LoanApplicationDocuments]') AND [c].[name] = N'ReviewComments');
    IF @var14 IS NOT NULL EXEC(N'ALTER TABLE [LoanApplicationDocuments] DROP CONSTRAINT ' + @var14 + ';');
    ALTER TABLE [LoanApplicationDocuments] ALTER COLUMN [ReviewComments] nvarchar(1000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    ALTER TABLE [LoanApplicationDocuments] ADD [IsCurrent] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    ALTER TABLE [LoanApplicationDocuments] ADD [RejectionReasonCode] nvarchar(50) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    ALTER TABLE [LoanApplicationDocuments] ADD [ReplacesDocumentId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    ALTER TABLE [LoanApplicationDocuments] ADD [Sha256Hash] nvarchar(64) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    ALTER TABLE [LoanApplicationDocuments] ADD [Version] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    DECLARE @var15 nvarchar(max);
    SELECT @var15 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[BorrowerVerificationDocuments]') AND [c].[name] = N'StorageKey');
    IF @var15 IS NOT NULL EXEC(N'ALTER TABLE [BorrowerVerificationDocuments] DROP CONSTRAINT ' + @var15 + ';');
    ALTER TABLE [BorrowerVerificationDocuments] ALTER COLUMN [StorageKey] nvarchar(500) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    DECLARE @var16 nvarchar(max);
    SELECT @var16 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[BorrowerVerificationDocuments]') AND [c].[name] = N'DocumentType');
    IF @var16 IS NOT NULL EXEC(N'ALTER TABLE [BorrowerVerificationDocuments] DROP CONSTRAINT ' + @var16 + ';');
    ALTER TABLE [BorrowerVerificationDocuments] ALTER COLUMN [DocumentType] nvarchar(150) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    DECLARE @var17 nvarchar(max);
    SELECT @var17 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AuditLogs]') AND [c].[name] = N'IpAddress');
    IF @var17 IS NOT NULL EXEC(N'ALTER TABLE [AuditLogs] DROP CONSTRAINT ' + @var17 + ';');
    ALTER TABLE [AuditLogs] ALTER COLUMN [IpAddress] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    DECLARE @var18 nvarchar(max);
    SELECT @var18 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AuditLogs]') AND [c].[name] = N'EntityName');
    IF @var18 IS NOT NULL EXEC(N'ALTER TABLE [AuditLogs] DROP CONSTRAINT ' + @var18 + ';');
    ALTER TABLE [AuditLogs] ALTER COLUMN [EntityName] nvarchar(200) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    DECLARE @var19 nvarchar(max);
    SELECT @var19 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AuditLogs]') AND [c].[name] = N'EntityId');
    IF @var19 IS NOT NULL EXEC(N'ALTER TABLE [AuditLogs] DROP CONSTRAINT ' + @var19 + ';');
    ALTER TABLE [AuditLogs] ALTER COLUMN [EntityId] nvarchar(200) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    DECLARE @var20 nvarchar(max);
    SELECT @var20 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AuditLogs]') AND [c].[name] = N'Description');
    IF @var20 IS NOT NULL EXEC(N'ALTER TABLE [AuditLogs] DROP CONSTRAINT ' + @var20 + ';');
    ALTER TABLE [AuditLogs] ALTER COLUMN [Description] nvarchar(4000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    DECLARE @var21 nvarchar(max);
    SELECT @var21 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AuditLogs]') AND [c].[name] = N'Action');
    IF @var21 IS NOT NULL EXEC(N'ALTER TABLE [AuditLogs] DROP CONSTRAINT ' + @var21 + ';');
    ALTER TABLE [AuditLogs] ALTER COLUMN [Action] nvarchar(200) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    CREATE INDEX [IX_RepaymentAllocations_RepaymentId] ON [RepaymentAllocations] ([RepaymentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    CREATE INDEX [IX_Notifications_UserId] ON [Notifications] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_LoanDisbursements_TransactionReference] ON [LoanDisbursements] ([TransactionReference]) WHERE [TransactionReference] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    CREATE INDEX [IX_LoanApplicationStatusHistories_LoanApplicationId_ChangedAt] ON [LoanApplicationStatusHistories] ([LoanApplicationId], [ChangedAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    CREATE INDEX [IX_LoanApplications_Status] ON [LoanApplications] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    EXEC(N'ALTER TABLE [LoanApplications] ADD CONSTRAINT [CK_LoanApplication_Request] CHECK ([RequestedAmount] > 0 AND [RequestedTermPeriods] > 0)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_LoanApplicationDocuments_LoanApplicationId_LoanProductRequiredDocumentId] ON [LoanApplicationDocuments] ([LoanApplicationId], [LoanProductRequiredDocumentId]) WHERE [IsCurrent] = 1 AND [LoanProductRequiredDocumentId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    CREATE INDEX [IX_LoanApplicationDocuments_ReplacesDocumentId] ON [LoanApplicationDocuments] ([ReplacesDocumentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    CREATE UNIQUE INDEX [IX_LoanApplicationDocuments_StorageKey] ON [LoanApplicationDocuments] ([StorageKey]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    CREATE INDEX [IX_BorrowerVerificationDocuments_BorrowerId_DocumentType_CreatedAt] ON [BorrowerVerificationDocuments] ([BorrowerId], [DocumentType], [CreatedAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    ALTER TABLE [BorrowerVerificationDocuments] ADD CONSTRAINT [FK_BorrowerVerificationDocuments_Borrowers_BorrowerId] FOREIGN KEY ([BorrowerId]) REFERENCES [Borrowers] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    ALTER TABLE [LoanApplicationDocuments] ADD CONSTRAINT [FK_LoanApplicationDocuments_AspNetUsers_ReviewedByUserId] FOREIGN KEY ([ReviewedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    ALTER TABLE [LoanApplicationDocuments] ADD CONSTRAINT [FK_LoanApplicationDocuments_LoanApplicationDocuments_ReplacesDocumentId] FOREIGN KEY ([ReplacesDocumentId]) REFERENCES [LoanApplicationDocuments] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    ALTER TABLE [LoanApplicationStatusHistories] ADD CONSTRAINT [FK_LoanApplicationStatusHistories_AspNetUsers_ChangedByUserId] FOREIGN KEY ([ChangedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    ALTER TABLE [Notifications] ADD CONSTRAINT [FK_Notifications_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117073010_Step1Foundations'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261117073010_Step1Foundations', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117084704_Step1Corrections'
)
BEGIN
    ALTER TABLE [AuditLogs] DROP CONSTRAINT [FK_AuditLogs_AspNetUsers_UserId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117084704_Step1Corrections'
)
BEGIN
    ALTER TABLE [Notifications] DROP CONSTRAINT [FK_Notifications_AspNetUsers_UserId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117084704_Step1Corrections'
)
BEGIN
    DROP INDEX [IX_RepaymentAllocations_RepaymentId] ON [RepaymentAllocations];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117084704_Step1Corrections'
)
BEGIN
    DROP INDEX [IX_Notifications_UserId] ON [Notifications];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117084704_Step1Corrections'
)
BEGIN
    ALTER TABLE [Repayments] ADD [RowVersion] rowversion NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117084704_Step1Corrections'
)
BEGIN
    EXEC(N'ALTER TABLE [RepaymentSchedules] ADD CONSTRAINT [CK_RepaymentSchedule_Amounts] CHECK ([PrincipalDue] >= 0 AND [InterestDue] >= 0 AND [FeesDue] >= 0 AND [TotalDue] >= 0 AND [AmountPaid] >= 0)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117084704_Step1Corrections'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Repayments_ExternalTransactionId] ON [Repayments] ([ExternalTransactionId]) WHERE [ExternalTransactionId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117084704_Step1Corrections'
)
BEGIN
    EXEC(N'ALTER TABLE [Repayments] ADD CONSTRAINT [CK_Repayment_Amount] CHECK ([Amount] > 0)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117084704_Step1Corrections'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RepaymentAllocations_RepaymentId_RepaymentScheduleId] ON [RepaymentAllocations] ([RepaymentId], [RepaymentScheduleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117084704_Step1Corrections'
)
BEGIN
    CREATE INDEX [IX_Notifications_UserId_IsRead] ON [Notifications] ([UserId], [IsRead]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117084704_Step1Corrections'
)
BEGIN
    EXEC(N'ALTER TABLE [Loans] ADD CONSTRAINT [CK_Loan_FinancialAmounts] CHECK ([PrincipalAmount] >= 0 AND [OutstandingBalance] >= 0 AND [TotalRepayable] >= 0)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117084704_Step1Corrections'
)
BEGIN
    EXEC(N'ALTER TABLE [LoanProductRequiredDocuments] ADD CONSTRAINT [CK_LoanProductRequiredDocument_Period] CHECK ([RequiredPeriodMonths] IS NULL OR [RequiredPeriodMonths] > 0)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117084704_Step1Corrections'
)
BEGIN
    EXEC(N'ALTER TABLE [LoanDisbursements] ADD CONSTRAINT [CK_LoanDisbursement_Amount] CHECK ([Amount] > 0)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117084704_Step1Corrections'
)
BEGIN
    CREATE INDEX [IX_AuditLogs_ActionDate] ON [AuditLogs] ([ActionDate]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117084704_Step1Corrections'
)
BEGIN
    CREATE INDEX [IX_AuditLogs_EntityName_EntityId] ON [AuditLogs] ([EntityName], [EntityId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117084704_Step1Corrections'
)
BEGIN
    ALTER TABLE [AuditLogs] ADD CONSTRAINT [FK_AuditLogs_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117084704_Step1Corrections'
)
BEGIN
    ALTER TABLE [Notifications] ADD CONSTRAINT [FK_Notifications_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117084704_Step1Corrections'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261117084704_Step1Corrections', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117185706_AddVerification'
)
BEGIN
    CREATE TABLE [EmploymentVerifications] (
        [Id] uniqueidentifier NOT NULL,
        [LoanApplicationId] uniqueidentifier NOT NULL,
        [Channel] int NOT NULL,
        [ContactedParty] nvarchar(max) NOT NULL,
        [ContactPersonName] nvarchar(max) NULL,
        [ContactDetailUsed] nvarchar(max) NOT NULL,
        [ContactIndependentlySourced] bit NOT NULL,
        [Outcome] int NOT NULL,
        [ConfirmedJobTitle] nvarchar(max) NULL,
        [ConfirmedContractType] int NULL,
        [ConfirmedStartDate] date NULL,
        [ConfirmedNetSalary] decimal(18,2) NULL,
        [Notes] nvarchar(max) NULL,
        [VerifiedByUserId] nvarchar(450) NOT NULL,
        [AttemptedAt] datetime2 NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_EmploymentVerifications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_EmploymentVerifications_AspNetUsers_VerifiedByUserId] FOREIGN KEY ([VerifiedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_EmploymentVerifications_LoanApplications_LoanApplicationId] FOREIGN KEY ([LoanApplicationId]) REFERENCES [LoanApplications] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117185706_AddVerification'
)
BEGIN
    CREATE TABLE [KycReviews] (
        [Id] uniqueidentifier NOT NULL,
        [BorrowerId] uniqueidentifier NOT NULL,
        [LoanApplicationId] uniqueidentifier NULL,
        [PreviousStatus] int NOT NULL,
        [Outcome] int NOT NULL,
        [IdentityMatchesProfile] bit NOT NULL,
        [DocumentsAppearGenuine] bit NOT NULL,
        [ReasonCode] nvarchar(max) NULL,
        [Notes] nvarchar(max) NULL,
        [ReviewedByUserId] nvarchar(450) NOT NULL,
        [ReviewedAt] datetime2 NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_KycReviews] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_KycReviews_AspNetUsers_ReviewedByUserId] FOREIGN KEY ([ReviewedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_KycReviews_Borrowers_BorrowerId] FOREIGN KEY ([BorrowerId]) REFERENCES [Borrowers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117185706_AddVerification'
)
BEGIN
    CREATE INDEX [IX_EmploymentVerifications_LoanApplicationId] ON [EmploymentVerifications] ([LoanApplicationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117185706_AddVerification'
)
BEGIN
    CREATE INDEX [IX_EmploymentVerifications_VerifiedByUserId] ON [EmploymentVerifications] ([VerifiedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117185706_AddVerification'
)
BEGIN
    CREATE INDEX [IX_KycReviews_BorrowerId] ON [KycReviews] ([BorrowerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117185706_AddVerification'
)
BEGIN
    CREATE INDEX [IX_KycReviews_ReviewedByUserId] ON [KycReviews] ([ReviewedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261117185706_AddVerification'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261117185706_AddVerification', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118110838_AddCreditAppraisal'
)
BEGIN
    ALTER TABLE [CreditAssessments] ADD [AssessedAmount] decimal(18,2) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118110838_AddCreditAppraisal'
)
BEGIN
    ALTER TABLE [CreditAssessments] ADD [AssessedAt] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118110838_AddCreditAppraisal'
)
BEGIN
    ALTER TABLE [CreditAssessments] ADD [AssessedTermPeriods] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118110838_AddCreditAppraisal'
)
BEGIN
    ALTER TABLE [CreditAssessments] ADD [CalculationVersion] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118110838_AddCreditAppraisal'
)
BEGIN
    ALTER TABLE [CreditAssessments] ADD [CreditPolicyVersionId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118110838_AddCreditAppraisal'
)
BEGIN
    ALTER TABLE [CreditAssessments] ADD [IsCurrent] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118110838_AddCreditAppraisal'
)
BEGIN
    ALTER TABLE [CreditAssessments] ADD [Notes] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118110838_AddCreditAppraisal'
)
BEGIN
    ALTER TABLE [CreditAssessments] ADD [RiskFlags] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118110838_AddCreditAppraisal'
)
BEGIN
    CREATE TABLE [CreditPolicyVersions] (
        [Id] uniqueidentifier NOT NULL,
        [VersionNumber] int NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [IsActive] bit NOT NULL,
        [EffectiveFrom] date NOT NULL,
        [MaxDebtServiceRatio] decimal(18,2) NOT NULL,
        [MinNetMonthlyIncome] decimal(18,2) NOT NULL,
        [MinDisposableAfterInstalment] decimal(18,2) NOT NULL,
        [CalculationVersion] nvarchar(max) NOT NULL,
        [ApprovedBy] nvarchar(max) NULL,
        [Notes] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_CreditPolicyVersions] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118110838_AddCreditAppraisal'
)
BEGIN
    CREATE INDEX [IX_CreditAssessments_CreditPolicyVersionId] ON [CreditAssessments] ([CreditPolicyVersionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118110838_AddCreditAppraisal'
)
BEGIN
    ALTER TABLE [CreditAssessments] ADD CONSTRAINT [FK_CreditAssessments_CreditPolicyVersions_CreditPolicyVersionId] FOREIGN KEY ([CreditPolicyVersionId]) REFERENCES [CreditPolicyVersions] ([Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261118110838_AddCreditAppraisal'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261118110838_AddCreditAppraisal', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120085721_AddDualApprovalThreshold'
)
BEGIN
    ALTER TABLE [CreditAssessments] DROP CONSTRAINT [FK_CreditAssessments_CreditPolicyVersions_CreditPolicyVersionId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120085721_AddDualApprovalThreshold'
)
BEGIN
    DROP INDEX [IX_CreditAssessments_LoanApplicationId] ON [CreditAssessments];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120085721_AddDualApprovalThreshold'
)
BEGIN
    ALTER TABLE [LoanApprovals] ADD [ApprovedAmount] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120085721_AddDualApprovalThreshold'
)
BEGIN
    ALTER TABLE [LoanApprovals] ADD [Conditions] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120085721_AddDualApprovalThreshold'
)
BEGIN
    DECLARE @var22 nvarchar(max);
    SELECT @var22 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CreditPolicyVersions]') AND [c].[name] = N'Notes');
    IF @var22 IS NOT NULL EXEC(N'ALTER TABLE [CreditPolicyVersions] DROP CONSTRAINT ' + @var22 + ';');
    ALTER TABLE [CreditPolicyVersions] ALTER COLUMN [Notes] nvarchar(2000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120085721_AddDualApprovalThreshold'
)
BEGIN
    DECLARE @var23 nvarchar(max);
    SELECT @var23 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CreditPolicyVersions]') AND [c].[name] = N'Name');
    IF @var23 IS NOT NULL EXEC(N'ALTER TABLE [CreditPolicyVersions] DROP CONSTRAINT ' + @var23 + ';');
    ALTER TABLE [CreditPolicyVersions] ALTER COLUMN [Name] nvarchar(150) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120085721_AddDualApprovalThreshold'
)
BEGIN
    DECLARE @var24 nvarchar(max);
    SELECT @var24 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CreditPolicyVersions]') AND [c].[name] = N'MaxDebtServiceRatio');
    IF @var24 IS NOT NULL EXEC(N'ALTER TABLE [CreditPolicyVersions] DROP CONSTRAINT ' + @var24 + ';');
    ALTER TABLE [CreditPolicyVersions] ALTER COLUMN [MaxDebtServiceRatio] decimal(9,4) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120085721_AddDualApprovalThreshold'
)
BEGIN
    DECLARE @var25 nvarchar(max);
    SELECT @var25 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CreditPolicyVersions]') AND [c].[name] = N'CalculationVersion');
    IF @var25 IS NOT NULL EXEC(N'ALTER TABLE [CreditPolicyVersions] DROP CONSTRAINT ' + @var25 + ';');
    ALTER TABLE [CreditPolicyVersions] ALTER COLUMN [CalculationVersion] nvarchar(20) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120085721_AddDualApprovalThreshold'
)
BEGIN
    DECLARE @var26 nvarchar(max);
    SELECT @var26 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CreditPolicyVersions]') AND [c].[name] = N'ApprovedBy');
    IF @var26 IS NOT NULL EXEC(N'ALTER TABLE [CreditPolicyVersions] DROP CONSTRAINT ' + @var26 + ';');
    ALTER TABLE [CreditPolicyVersions] ALTER COLUMN [ApprovedBy] nvarchar(450) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120085721_AddDualApprovalThreshold'
)
BEGIN
    ALTER TABLE [CreditPolicyVersions] ADD [DualApprovalAbove] decimal(18,2) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120085721_AddDualApprovalThreshold'
)
BEGIN
    DECLARE @var27 nvarchar(max);
    SELECT @var27 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CreditAssessments]') AND [c].[name] = N'RiskFlags');
    IF @var27 IS NOT NULL EXEC(N'ALTER TABLE [CreditAssessments] DROP CONSTRAINT ' + @var27 + ';');
    ALTER TABLE [CreditAssessments] ALTER COLUMN [RiskFlags] nvarchar(1000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120085721_AddDualApprovalThreshold'
)
BEGIN
    DECLARE @var28 nvarchar(max);
    SELECT @var28 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CreditAssessments]') AND [c].[name] = N'Notes');
    IF @var28 IS NOT NULL EXEC(N'ALTER TABLE [CreditAssessments] DROP CONSTRAINT ' + @var28 + ';');
    ALTER TABLE [CreditAssessments] ALTER COLUMN [Notes] nvarchar(2000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120085721_AddDualApprovalThreshold'
)
BEGIN
    DECLARE @var29 nvarchar(max);
    SELECT @var29 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CreditAssessments]') AND [c].[name] = N'CalculationVersion');
    IF @var29 IS NOT NULL EXEC(N'ALTER TABLE [CreditAssessments] DROP CONSTRAINT ' + @var29 + ';');
    ALTER TABLE [CreditAssessments] ALTER COLUMN [CalculationVersion] nvarchar(20) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120085721_AddDualApprovalThreshold'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_CreditPolicyVersions_IsActive] ON [CreditPolicyVersions] ([IsActive]) WHERE [IsActive] = 1');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120085721_AddDualApprovalThreshold'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CreditPolicyVersions_VersionNumber] ON [CreditPolicyVersions] ([VersionNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120085721_AddDualApprovalThreshold'
)
BEGIN
    CREATE INDEX [IX_CreditAssessments_LoanApplicationId_IsCurrent] ON [CreditAssessments] ([LoanApplicationId], [IsCurrent]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120085721_AddDualApprovalThreshold'
)
BEGIN
    ALTER TABLE [CreditAssessments] ADD CONSTRAINT [FK_CreditAssessments_CreditPolicyVersions_CreditPolicyVersionId] FOREIGN KEY ([CreditPolicyVersionId]) REFERENCES [CreditPolicyVersions] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120085721_AddDualApprovalThreshold'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261120085721_AddDualApprovalThreshold', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120092237_AddApplicantCreditPolicyPublication'
)
BEGIN
    CREATE TABLE [ApplicantCreditPolicyPublications] (
        [Id] uniqueidentifier NOT NULL,
        [VersionNumber] int NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [IsPublished] bit NOT NULL,
        [EffectiveFrom] date NULL,
        [PublishedAt] datetime2 NULL,
        [PublishedByUserId] nvarchar(450) NULL,
        [PurposeAndScope] nvarchar(max) NOT NULL,
        [EligibilityAndDocuments] nvarchar(max) NOT NULL,
        [AssessmentAndDecision] nvarchar(max) NOT NULL,
        [PricingAndOffers] nvarchar(max) NOT NULL,
        [RepaymentAndComplaints] nvarchar(max) NOT NULL,
        [PersonalInformation] nvarchar(max) NOT NULL,
        [ImportantNotice] nvarchar(max) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_ApplicantCreditPolicyPublications] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120092237_AddApplicantCreditPolicyPublication'
)
BEGIN
    CREATE TABLE [ApplicantCreditPolicyReferences] (
        [Id] uniqueidentifier NOT NULL,
        [ApplicantCreditPolicyPublicationId] uniqueidentifier NOT NULL,
        [Title] nvarchar(250) NOT NULL,
        [Description] nvarchar(1000) NOT NULL,
        [Url] nvarchar(1000) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_ApplicantCreditPolicyReferences] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ApplicantCreditPolicyReferences_ApplicantCreditPolicyPublications_ApplicantCreditPolicyPublicationId] FOREIGN KEY ([ApplicantCreditPolicyPublicationId]) REFERENCES [ApplicantCreditPolicyPublications] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120092237_AddApplicantCreditPolicyPublication'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_ApplicantCreditPolicyPublications_IsPublished] ON [ApplicantCreditPolicyPublications] ([IsPublished]) WHERE [IsPublished] = 1');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120092237_AddApplicantCreditPolicyPublication'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ApplicantCreditPolicyPublications_VersionNumber] ON [ApplicantCreditPolicyPublications] ([VersionNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120092237_AddApplicantCreditPolicyPublication'
)
BEGIN
    CREATE INDEX [IX_ApplicantCreditPolicyReferences_ApplicantCreditPolicyPublicationId] ON [ApplicantCreditPolicyReferences] ([ApplicantCreditPolicyPublicationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120092237_AddApplicantCreditPolicyPublication'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261120092237_AddApplicantCreditPolicyPublication', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120130636_AddOffersAndAgreements'
)
BEGIN
    CREATE TABLE [LoanOffers] (
        [Id] uniqueidentifier NOT NULL,
        [LoanApplicationId] uniqueidentifier NOT NULL,
        [Version] int NOT NULL,
        [Status] int NOT NULL,
        [IssuedAt] datetime2 NOT NULL,
        [ExpiresAt] datetime2 NOT NULL,
        [IssuedByUserId] nvarchar(450) NOT NULL,
        [ProductCodeSnapshot] nvarchar(30) NOT NULL,
        [ProductNameSnapshot] nvarchar(150) NOT NULL,
        [CurrencyCode] nvarchar(3) NOT NULL,
        [Principal] decimal(18,2) NOT NULL,
        [AnnualInterestRate] decimal(9,4) NOT NULL,
        [InterestMethod] int NOT NULL,
        [RepaymentFrequency] int NOT NULL,
        [TermPeriods] int NOT NULL,
        [ProcessingFee] decimal(18,2) NOT NULL,
        [TotalInterest] decimal(18,2) NOT NULL,
        [TotalRepayable] decimal(18,2) NOT NULL,
        [InstalmentAmount] decimal(18,2) NOT NULL,
        [FirstDueDate] date NOT NULL,
        [MaturityDate] date NOT NULL,
        [ScheduleJson] nvarchar(max) NOT NULL,
        [Conditions] nvarchar(2000) NULL,
        [AcceptedAt] datetime2 NULL,
        [AcceptedByUserId] nvarchar(450) NULL,
        [DeclineReason] nvarchar(1000) NULL,
        [RowVersion] rowversion NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_LoanOffers] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_LoanOffer_Amounts] CHECK ([Principal] > 0 AND [TotalRepayable] > 0 AND [InstalmentAmount] > 0),
        CONSTRAINT [FK_LoanOffers_AspNetUsers_AcceptedByUserId] FOREIGN KEY ([AcceptedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LoanOffers_AspNetUsers_IssuedByUserId] FOREIGN KEY ([IssuedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LoanOffers_LoanApplications_LoanApplicationId] FOREIGN KEY ([LoanApplicationId]) REFERENCES [LoanApplications] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120130636_AddOffersAndAgreements'
)
BEGIN
    CREATE TABLE [LoanAgreements] (
        [Id] uniqueidentifier NOT NULL,
        [LoanApplicationId] uniqueidentifier NOT NULL,
        [LoanOfferId] uniqueidentifier NOT NULL,
        [AgreementNumber] nvarchar(60) NOT NULL,
        [TemplateVersion] nvarchar(30) NOT NULL,
        [Text] nvarchar(max) NOT NULL,
        [Sha256Hash] nvarchar(64) NOT NULL,
        [Status] int NOT NULL,
        [GeneratedAt] datetime2 NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_LoanAgreements] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LoanAgreements_LoanApplications_LoanApplicationId] FOREIGN KEY ([LoanApplicationId]) REFERENCES [LoanApplications] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_LoanAgreements_LoanOffers_LoanOfferId] FOREIGN KEY ([LoanOfferId]) REFERENCES [LoanOffers] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120130636_AddOffersAndAgreements'
)
BEGIN
    CREATE TABLE [AgreementSignatures] (
        [Id] uniqueidentifier NOT NULL,
        [LoanAgreementId] uniqueidentifier NOT NULL,
        [SignedByUserId] nvarchar(450) NOT NULL,
        [SignedAt] datetime2 NOT NULL,
        [Method] nvarchar(50) NOT NULL,
        [AgreementHash] nvarchar(64) NOT NULL,
        [IpAddress] nvarchar(100) NULL,
        [UserAgent] nvarchar(500) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_AgreementSignatures] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AgreementSignatures_AspNetUsers_SignedByUserId] FOREIGN KEY ([SignedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_AgreementSignatures_LoanAgreements_LoanAgreementId] FOREIGN KEY ([LoanAgreementId]) REFERENCES [LoanAgreements] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120130636_AddOffersAndAgreements'
)
BEGIN
    CREATE UNIQUE INDEX [IX_AgreementSignatures_LoanAgreementId] ON [AgreementSignatures] ([LoanAgreementId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120130636_AddOffersAndAgreements'
)
BEGIN
    CREATE INDEX [IX_AgreementSignatures_SignedByUserId] ON [AgreementSignatures] ([SignedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120130636_AddOffersAndAgreements'
)
BEGIN
    CREATE UNIQUE INDEX [IX_LoanAgreements_AgreementNumber] ON [LoanAgreements] ([AgreementNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120130636_AddOffersAndAgreements'
)
BEGIN
    CREATE INDEX [IX_LoanAgreements_LoanApplicationId] ON [LoanAgreements] ([LoanApplicationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120130636_AddOffersAndAgreements'
)
BEGIN
    CREATE UNIQUE INDEX [IX_LoanAgreements_LoanOfferId] ON [LoanAgreements] ([LoanOfferId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120130636_AddOffersAndAgreements'
)
BEGIN
    CREATE INDEX [IX_LoanOffers_AcceptedByUserId] ON [LoanOffers] ([AcceptedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120130636_AddOffersAndAgreements'
)
BEGIN
    CREATE INDEX [IX_LoanOffers_IssuedByUserId] ON [LoanOffers] ([IssuedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120130636_AddOffersAndAgreements'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_LoanOffers_LoanApplicationId] ON [LoanOffers] ([LoanApplicationId]) WHERE [Status] IN (0, 1)');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120130636_AddOffersAndAgreements'
)
BEGIN
    CREATE UNIQUE INDEX [IX_LoanOffers_LoanApplicationId_Version] ON [LoanOffers] ([LoanApplicationId], [Version]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120130636_AddOffersAndAgreements'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261120130636_AddOffersAndAgreements', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120205805_CompleteDisbursementWorkflow'
)
BEGIN
    ALTER TABLE [Loans] ADD [LoanOfferId] uniqueidentifier NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120205805_CompleteDisbursementWorkflow'
)
BEGIN
    ALTER TABLE [LoanDisbursements] ADD [IdempotencyKey] nvarchar(64) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120205805_CompleteDisbursementWorkflow'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Loans_LoanOfferId] ON [Loans] ([LoanOfferId]) WHERE [LoanOfferId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120205805_CompleteDisbursementWorkflow'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_LoanDisbursements_IdempotencyKey] ON [LoanDisbursements] ([IdempotencyKey]) WHERE [IdempotencyKey] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120205805_CompleteDisbursementWorkflow'
)
BEGIN
    ALTER TABLE [Loans] ADD CONSTRAINT [FK_Loans_LoanOffers_LoanOfferId] FOREIGN KEY ([LoanOfferId]) REFERENCES [LoanOffers] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120205805_CompleteDisbursementWorkflow'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261120205805_CompleteDisbursementWorkflow', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261120210516_AddDisbursement'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261120210516_AddDisbursement', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121105939_AddRepaymentReversal'
)
BEGIN
    ALTER TABLE [Repayments] ADD [ReversalReason] nvarchar(500) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121105939_AddRepaymentReversal'
)
BEGIN
    ALTER TABLE [Repayments] ADD [ReversedAt] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121105939_AddRepaymentReversal'
)
BEGIN
    ALTER TABLE [Repayments] ADD [ReversedByUserId] nvarchar(450) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121105939_AddRepaymentReversal'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261121105939_AddRepaymentReversal', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121180556_DocumentScreening'
)
BEGIN
    ALTER TABLE [LoanApplicationDocuments] ADD [ScreenedAt] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121180556_DocumentScreening'
)
BEGIN
    ALTER TABLE [LoanApplicationDocuments] ADD [ScreeningDetailsJson] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121180556_DocumentScreening'
)
BEGIN
    ALTER TABLE [LoanApplicationDocuments] ADD [ScreeningStartedAt] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121180556_DocumentScreening'
)
BEGIN
    ALTER TABLE [LoanApplicationDocuments] ADD [ScreeningStatus] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121180556_DocumentScreening'
)
BEGIN
    ALTER TABLE [LoanApplicationDocuments] ADD [ScreeningSummary] nvarchar(500) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121180556_DocumentScreening'
)
BEGIN
    CREATE INDEX [IX_LoanApplicationDocuments_ScreeningStatus] ON [LoanApplicationDocuments] ([ScreeningStatus]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121180556_DocumentScreening'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261121180556_DocumentScreening', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203155840_AddMpesaDisbursementTracking'
)
BEGIN
    ALTER TABLE [LoanDisbursements] ADD [MpesaConversationId] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203155840_AddMpesaDisbursementTracking'
)
BEGIN
    ALTER TABLE [LoanDisbursements] ADD [MpesaOriginatorConversationId] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203155840_AddMpesaDisbursementTracking'
)
BEGIN
    ALTER TABLE [LoanDisbursements] ADD [MpesaResultCode] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203155840_AddMpesaDisbursementTracking'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_LoanDisbursements_MpesaOriginatorConversationId] ON [LoanDisbursements] ([MpesaOriginatorConversationId]) WHERE [MpesaOriginatorConversationId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261203155840_AddMpesaDisbursementTracking'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261203155840_AddMpesaDisbursementTracking', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211072229_PersistApplicationRecommender'
)
BEGIN
    ALTER TABLE [LoanApplications] ADD [RecommendedByUserId] nvarchar(450) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211072229_PersistApplicationRecommender'
)
BEGIN

    EXEC(N'
    UPDATE application
    SET [RecommendedByUserId] = recommendation.[ChangedByUserId]
    FROM [LoanApplications] AS application
    CROSS APPLY (
        SELECT TOP (1) [ChangedByUserId]
        FROM [LoanApplicationStatusHistories]
        WHERE [LoanApplicationId] = application.[Id]
          AND [NewStatus] = 4
        ORDER BY [ChangedAt] DESC, [Id] DESC
    ) recommendation
    WHERE recommendation.[ChangedByUserId] IS NOT NULL;
    ')
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211072229_PersistApplicationRecommender'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261211072229_PersistApplicationRecommender', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211073153_AddLinkedRepaymentReversals'
)
BEGIN
    CREATE TABLE [RepaymentReversals] (
        [Id] uniqueidentifier NOT NULL,
        [RepaymentId] uniqueidentifier NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [Reason] nvarchar(500) NOT NULL,
        [ReversedAt] datetime2 NOT NULL,
        [ReversedByUserId] nvarchar(450) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_RepaymentReversals] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_RepaymentReversal_Amount] CHECK ([Amount] > 0),
        CONSTRAINT [FK_RepaymentReversals_AspNetUsers_ReversedByUserId] FOREIGN KEY ([ReversedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_RepaymentReversals_Repayments_RepaymentId] FOREIGN KEY ([RepaymentId]) REFERENCES [Repayments] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211073153_AddLinkedRepaymentReversals'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RepaymentReversals_RepaymentId] ON [RepaymentReversals] ([RepaymentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211073153_AddLinkedRepaymentReversals'
)
BEGIN
    CREATE INDEX [IX_RepaymentReversals_ReversedByUserId] ON [RepaymentReversals] ([ReversedByUserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211073153_AddLinkedRepaymentReversals'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261211073153_AddLinkedRepaymentReversals', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211131228_SetSalariedProductRateTo26Percent'
)
BEGIN
    UPDATE [LoanProducts] SET [AnnualInterestRate] = 26 WHERE [ProductCode] = N'SAL-PL';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211131228_SetSalariedProductRateTo26Percent'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261211131228_SetSalariedProductRateTo26Percent', N'10.0.14');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212062247_SetMonthlyInterestRateTo12Percent'
)
BEGIN
    DECLARE @var30 nvarchar(max);
    SELECT @var30 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Loans]') AND [c].[name] = N'AnnualInterestRate');
    IF @var30 IS NOT NULL EXEC(N'ALTER TABLE [Loans] DROP CONSTRAINT ' + @var30 + ';');
    ALTER TABLE [Loans] ALTER COLUMN [AnnualInterestRate] decimal(18,4) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212062247_SetMonthlyInterestRateTo12Percent'
)
BEGIN
    ALTER TABLE [Loans] ADD [InterestRateBasis] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212062247_SetMonthlyInterestRateTo12Percent'
)
BEGIN
    DECLARE @var31 nvarchar(max);
    SELECT @var31 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[LoanProducts]') AND [c].[name] = N'AnnualInterestRate');
    IF @var31 IS NOT NULL EXEC(N'ALTER TABLE [LoanProducts] DROP CONSTRAINT ' + @var31 + ';');
    ALTER TABLE [LoanProducts] ALTER COLUMN [AnnualInterestRate] decimal(18,4) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212062247_SetMonthlyInterestRateTo12Percent'
)
BEGIN
    ALTER TABLE [LoanProducts] ADD [InterestRateBasis] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212062247_SetMonthlyInterestRateTo12Percent'
)
BEGIN
    DECLARE @var32 nvarchar(max);
    SELECT @var32 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[LoanOffers]') AND [c].[name] = N'AnnualInterestRate');
    IF @var32 IS NOT NULL EXEC(N'ALTER TABLE [LoanOffers] DROP CONSTRAINT ' + @var32 + ';');
    ALTER TABLE [LoanOffers] ALTER COLUMN [AnnualInterestRate] decimal(18,4) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212062247_SetMonthlyInterestRateTo12Percent'
)
BEGIN
    ALTER TABLE [LoanOffers] ADD [InterestRateBasis] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212062247_SetMonthlyInterestRateTo12Percent'
)
BEGIN
    ALTER TABLE [LoanApplications] ADD [InterestMethodSnapshot] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212062247_SetMonthlyInterestRateTo12Percent'
)
BEGIN
    ALTER TABLE [LoanApplications] ADD [InterestRateBasisSnapshot] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212062247_SetMonthlyInterestRateTo12Percent'
)
BEGIN
    ALTER TABLE [LoanApplications] ADD [InterestRateSnapshot] decimal(18,4) NOT NULL DEFAULT 0.0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212062247_SetMonthlyInterestRateTo12Percent'
)
BEGIN
    EXEC(N'
    UPDATE application
    SET [InterestRateSnapshot] = product.[AnnualInterestRate],
        [InterestRateBasisSnapshot] = product.[InterestRateBasis],
        [InterestMethodSnapshot] = product.[InterestMethod]
    FROM [dbo].[LoanApplications] AS application
    INNER JOIN [dbo].[LoanProducts] AS product ON product.[Id] = application.[LoanProductId];

    INSERT INTO [dbo].[AuditLogs]
        ([Id], [UserId], [Action], [EntityName], [EntityId], [Description], [ChangesJson], [ActionDate], [CreatedAt])
    SELECT NEWID(), NULL, N''LoanProductRateChangedTo12Percent'', N''LoanProduct'', CONVERT(nvarchar(36), product.[Id]),
           CONCAT(N''System migration changed rate for '', product.[ProductName], N'' ('', product.[ProductCode], N'').''),
           CONCAT(N''{"oldRate":'', CONVERT(nvarchar(50), product.[AnnualInterestRate]),
                  N'',"oldBasis":'', CONVERT(nvarchar(11), product.[InterestRateBasis]),
                  N'',"newRate":12,"newBasis":1,"updatedBy":"system"}''),
           SYSUTCDATETIME(), SYSUTCDATETIME()
    FROM [dbo].[LoanProducts] AS product;

    UPDATE [dbo].[LoanProducts]
    SET [AnnualInterestRate] = 12,
        [InterestRateBasis] = 1;
    ');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212062247_SetMonthlyInterestRateTo12Percent'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261212062247_SetMonthlyInterestRateTo12Percent', N'10.0.14');
END;

COMMIT;
GO

