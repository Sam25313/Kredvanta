# Financial statements

Borrowers can prepare a preview using up to 50 described entries for assets, liabilities, income, and expenses. Net profit or loss is total income less total expenditure. Equity is calculated as total assets less total liabilities, so the balance sheet reconciles as Assets = Liabilities + Equity. Preview data is stored against the signed-in user and report downloads are owner-scoped.

After previewing, the borrower starts payment through the Daraja STK flow. Only a verified successful callback unlocks downloadable PDF and Excel financial statements. The Excel file contains separate Profit and Loss and Balance Sheet tabs; the PDF is formatted for printing. The statements are based on user-entered figures and are not audited or accounting advice.

Administrators can change the generation fee under Admin → Settings. The value is stored in `ApplicationSettings` and copied onto each preview, so a later fee change does not alter an in-progress report. The initial fee is KSh 50 (`FinancialStatements:GenerationFee` in configuration is the fallback). Since Daraja STK amounts are whole shillings, the admin form accepts whole-KSh fees only.

## M-Pesa STK Push configuration

Financial statement reports use the administrator-configured generation fee (initially KSh 50). Downloads are available only after the application receives and validates a successful STK callback for the expected amount, receipt, and phone number. Configure Daraja credentials using a secret store or environment variables; do not commit credentials.

Required configuration keys under the `Mpesa` section:

- `Environment`: `Sandbox` or `Production` (defaults to `Sandbox`).
- `ConsumerKey`, `ConsumerSecret`, `Shortcode` (or legacy `BusinessShortCode`), and `Passkey` (or legacy `StkPasskey`).
- `CallbackBaseUrl` (public HTTPS site base URL) or an explicit `StkCallbackUrl`.
- `CallbackToken`: a private random value of at least 32 characters.

For environment-variable deployment, set `Mpesa__Environment`, `Mpesa__ConsumerKey`, `Mpesa__ConsumerSecret`, `Mpesa__Shortcode`, `Mpesa__Passkey`, `Mpesa__CallbackBaseUrl`, and `Mpesa__CallbackToken`. The application derives `/integrations/mpesa/business-funding` from `CallbackBaseUrl`; alternatively configure `Mpesa__StkCallbackUrl` to that full public HTTPS endpoint. The callback token is appended automatically. If STK is still reported as unconfigured, the borrower page and production startup log identify the missing setting names only; they never log configured values. Configure the matching Daraja shortcode and STK product, and test the full prompt/callback flow in Sandbox before enabling Production.

## Database migration

The report table and indexes are created by migration `20261214074945_AddBusinessFundingReports`. Financial statement JSON columns and the `ApplicationSettings` table are added by migration `20261214175154_AddFinancialStatementsAndPricing`. Generate an idempotent deployment script, verify the live database migration history, and take a current backup before applying pending migrations. No production database was accessed or changed by this implementation.
