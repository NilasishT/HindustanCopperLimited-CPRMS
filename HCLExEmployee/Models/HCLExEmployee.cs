using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Web.UI.WebControls;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Configuration;
using System.Globalization;
using System.Reflection;

namespace HCLExEmployee.Models
{
    public class HCLExEmployeeContext : DbContext
    {
        public HCLExEmployeeContext()
            : base("name=HCLExEmployeeEntities")
        {
        }

        //HCLExEmployee
        public DbSet<AuditLog> AuditLog { get; set; }
        public DbSet<tbl_mstAdminUser> tbl_mstAdminUser { get; set; }
        public DbSet<tbl_mstFinancialYear> tbl_mstFinancialYear { get; set; }
        public DbSet<tbl_mstInsuranceSlab> tbl_mstInsuranceSlab { get; set; }
        public DbSet<tbl_mstAgeBand> tbl_mstAgeBand { get; set; }
        public DbSet<tbl_mstBIDR> tbl_mstBIDR { get; set; }
        public DbSet<tbl_mstExEmployee_Beneficiary> tbl_mstExEmployee_Beneficiary { get; set; }
        public DbSet<tbl_mstExEmployeeProfileDetails> tbl_mstExEmployeeProfileDetails { get; set; }
        public DbSet<tbl_mstOfficeMaster> tbl_mstOfficeMaster { get; set; }
        public DbSet<tbl_EmployeeInsuranceTransaction> tbl_EmployeeInsuranceTransaction { get; set; }
        public DbSet<tbl_transactions> tbl_transactions { get; set; }
        public DbSet<tbl_mstExEmployeeGrade> tbl_mstExEmployeeGrade { get; set; }
        public DbSet<tbl_PaymentButtonFeatures> tbl_PaymentButtonFeatures { get; set; }
        


        //Views
        public DbSet<VW_ExEmployeeBeneficiary> VW_ExEmployeeBeneficiary { get; set; }
        public DbSet<VW_ExEmployeeBeneficiary_NEW> VW_ExEmployeeBeneficiary_NEW { get; set; }
        
        public DbSet<VW_ExEmployeeBeneficiary1> VW_ExEmployeeBeneficiary1 { get; set; }
        public DbSet<VW_InsuranceBIDRAgeBand> VW_InsuranceBIDRAgeBand { get; set; }
        public DbSet<VWExEmployeeInsuranceDetails> VWExEmployeeInsuranceDetails { get; set; }
        public DbSet<VWExEmployeeProfileDetails> VWExEmployeeProfileDetails { get; set; }
        public DbSet<VWExEmployeeProfileDetails_New> VWExEmployeeProfileDetails_New { get; set; }
        
        public DbSet<VW_ExEmployeeBeneficiaryAll> VW_ExEmployeeBeneficiaryAll { get; set; }
        public DbSet<VW_ExEmployeeBeneficiaryAllSSG> VW_ExEmployeeBeneficiaryAllSSG { get; set; }
        public DbSet<VW_ExEmployeeInformationDetailsSSG> VW_ExEmployeeInformationDetailsSSG { get; set; }
        //public DbSet<VW_ExEmployeeInformationDetailsSSG> VW_ExEmployeeInformationDetailsSSG_NEW { get; set; }
        

        public DbSet<VWTransactionInsuranceDetails> VWTransactionInsuranceDetails { get; set; }
        public DbSet<VW_TransactionInsuranceDetailsNew> VW_TransactionInsuranceDetailsNew { get; set; }
        public DbSet<VW_TransactionsExEmployee> VW_TransactionsExEmployee { get; set; }

        







        //HCLExEmployee
        public DbSet<Login> Login { get; set; }
        public DbSet<tbl_mstUser> tbl_mstUser { get; set; }
        public DbSet<tbl_userMenu> tbl_userMenu { get; set; }       
        public DbSet<tbl_mstRegistration> tbl_mstRegistration { get; set; }        


        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<tbl_mstAdminUser>().HasKey(p => p.pk_intAdminId);
            modelBuilder.Entity<tbl_mstAdminUser>().Property(c => c.pk_intAdminId)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);


            modelBuilder.Entity<tbl_mstAdminUser>().HasKey(p => p.pk_intAdminId);
            modelBuilder.Entity<tbl_mstAdminUser>().Property(c => c.pk_intAdminId)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            base.OnModelCreating(modelBuilder);
        }
        public List<MenuModel> GetUserRightList(int userId)
        {
            return this.Database.SqlQuery<MenuModel>(
            "stp_getUserMenuRightList {0}", userId).ToList<MenuModel>();
        }
        public List<MenuModel> GetUserMenu(int userId, string userType)
        {
            return this.Database.SqlQuery<MenuModel>(
                "stp_GetUserMenu {0},{1}", userId, userType).ToList<MenuModel>();
        }
        public override int SaveChanges()
        {
            foreach (var ent in this.ChangeTracker.Entries().Where(p => p.State == System.Data.Entity.EntityState.Added || p.State == System.Data.Entity.EntityState.Deleted || p.State == System.Data.Entity.EntityState.Modified))
            {
                // For each changed record, get the audit record entries and add them
                foreach (AuditLog x in GetAuditRecordsForChange(ent))
                {
                    this.AuditLog.Add(x);
                }
            }
            base.Configuration.ValidateOnSaveEnabled = false;
            // Call the original SaveChanges(), which will save both the changes made and the audit records
            return base.SaveChanges();
        }
        private List<AuditLog> GetAuditRecordsForChange(DbEntityEntry dbEntry)
        {
            List<AuditLog> result = new List<AuditLog>();
            DateTime changeTime = DateTime.UtcNow;
            // Get the Table() attribute, if one exists
            //TableAttribute tableAttr = dbEntry.Entity.GetType().GetCustomAttributes(typeof(TableAttribute), false).SingleOrDefault() as TableAttribute;

            TableAttribute tableAttr = dbEntry.Entity.GetType().GetCustomAttributes(typeof(TableAttribute), true).SingleOrDefault() as TableAttribute;

            // Get table name (if it has a Table attribute, use that, otherwise get the pluralized name)
            string tableName = tableAttr != null ? tableAttr.Name : dbEntry.Entity.GetType().Name;

            // Get primary key value (If you have more than one key column, this will need to be adjusted)
            var keyNames = dbEntry.Entity.GetType().GetProperties().Where(p => p.GetCustomAttributes(typeof(KeyAttribute), false).Count() > 0).ToList();

            string keyName = keyNames[0].Name; //dbEntry.Entity.GetType().GetProperties().Single(p => p.GetCustomAttributes(typeof(KeyAttribute), false).Count() > 0).Name;

            if (dbEntry.State == System.Data.Entity.EntityState.Added)
            {
                // For Inserts, just add the whole record
                // If the entity implements IDescribableEntity, use the description from Describe(), otherwise use ToString()

                foreach (string propertyName in dbEntry.CurrentValues.PropertyNames)
                {
                    result.Add(new AuditLog()
                    {
                        AuditLogId = Guid.NewGuid(),
                        UserId = Convert.ToString(System.Web.HttpContext.Current.Session["pk_intAdminId"]),
                        HostAddress = HttpContext.Current.Request.UserHostAddress.ToString(),
                        EventDateUTC = changeTime,
                        EventType = "A",    // Added
                        TableName = tableName,
                        RecordId = Convert.ToInt64(dbEntry.CurrentValues.GetValue<object>(keyName)),
                        ColumnName = propertyName,
                        NewValue = dbEntry.CurrentValues.GetValue<object>(propertyName) == null ? null : dbEntry.CurrentValues.GetValue<object>(propertyName).ToString()
                    }
                   );
                }
            }
            else if (dbEntry.State == System.Data.Entity.EntityState.Deleted)
            {
                // Same with deletes, do the whole record, and use either the description from Describe() or ToString()
                result.Add(new AuditLog()
                {
                    AuditLogId = Guid.NewGuid(),
                    UserId = Convert.ToString(System.Web.HttpContext.Current.Session["pk_intAdminId"]),
                    HostAddress = HttpContext.Current.Request.UserHostAddress.ToString(),
                    EventDateUTC = changeTime,
                    EventType = "D", // Deleted
                    TableName = tableName,
                    RecordId = Convert.ToInt64(dbEntry.OriginalValues.GetValue<object>(keyName)),
                    ColumnName = "*ALL"
                    //NewValue = (dbEntry.OriginalValues.ToObject() is IDescribableEntity) ? (dbEntry.OriginalValues.ToObject() as IDescribableEntity).Describe() : dbEntry.OriginalValues.ToObject().ToString()
                }
                    );
            }
            else if (dbEntry.State == System.Data.Entity.EntityState.Modified)
            {
                foreach (string propertyName in dbEntry.OriginalValues.PropertyNames)
                {
                    // For updates, we only want to capture the columns that actually changed

                    if (!object.Equals(dbEntry.GetDatabaseValues().GetValue<object>(propertyName), dbEntry.CurrentValues.GetValue<object>(propertyName)))
                    {
                        result.Add(new AuditLog()
                        {
                            AuditLogId = Guid.NewGuid(),
                            UserId = Convert.ToString(System.Web.HttpContext.Current.Session["pk_intAdminId"]),
                            HostAddress = HttpContext.Current.Request.UserHostAddress.ToString(),
                            EventDateUTC = changeTime,
                            EventType = "M",    // Modified
                            TableName = tableName,
                            RecordId = Convert.ToInt64(dbEntry.OriginalValues.GetValue<object>(keyName)),
                            ColumnName = propertyName,
                            OriginalValue = dbEntry.GetDatabaseValues().GetValue<object>(propertyName) == null ? null : dbEntry.GetDatabaseValues().GetValue<object>(propertyName).ToString(),
                            NewValue = dbEntry.CurrentValues.GetValue<object>(propertyName) == null ? null : dbEntry.CurrentValues.GetValue<object>(propertyName).ToString()
                        }
                            );
                    }
                }
            }
            // Otherwise, don't do anything, we don't care about Unchanged or Detached entities            
            return result;
        }

       
    }

    public class RequiredIfAttribute : ValidationAttribute
    {
        private String PropertyName { get; set; }
        private String ErrorMessage { get; set; }
        private Object DesiredValue { get; set; }

        public RequiredIfAttribute(String propertyName, Object desiredvalue, String errormessage)
        {
            this.PropertyName = propertyName;
            this.DesiredValue = desiredvalue;
            this.ErrorMessage = errormessage;
        }

        protected override ValidationResult IsValid(object value, ValidationContext context)
        {
            Object instance = context.ObjectInstance;
            Type type = instance.GetType();
            Object proprtyvalue = type.GetProperty(PropertyName).GetValue(instance, null);
            if (proprtyvalue != null && DesiredValue.ToString().Contains(proprtyvalue.ToString()) && value == null)
            {
                return new ValidationResult(ErrorMessage);
            }
            if (proprtyvalue != null && !DesiredValue.ToString().Contains(proprtyvalue.ToString()) && value != null)
            {
                return new ValidationResult(ErrorMessage.Replace("is", "is not"));
            }
            return ValidationResult.Success;
        }
    }

    public class RequiredIfNotAttribute : ValidationAttribute
    {
        private String PropertyName { get; set; }
        private String ErrorMessage { get; set; }
        private Object DesiredValue { get; set; }

        public RequiredIfNotAttribute(String propertyName, Object desiredvalue, String errormessage)
        {
            this.PropertyName = propertyName;
            this.DesiredValue = desiredvalue;
            this.ErrorMessage = errormessage;
        }

        protected override ValidationResult IsValid(object value, ValidationContext context)
        {
            Object instance = context.ObjectInstance;
            Type type = instance.GetType();
            Object proprtyvalue = type.GetProperty(PropertyName).GetValue(instance, null);
            if (proprtyvalue != null && proprtyvalue.ToString() != DesiredValue.ToString() && value == null)
            {
                return new ValidationResult(ErrorMessage);
            }
            return ValidationResult.Success;
        }
    }

    public class NumericLessThanAttribute : ValidationAttribute
    {
        private const string lessThanErrorMessage = "{0} must be less than {1}.";
        private const string lessThanOrEqualToErrorMessage = "{0} must be less than or equal to {1}.";

        public string OtherProperty { get; private set; }

        private bool allowEquality;

        public bool AllowEquality
        {
            get { return this.allowEquality; }
            set
            {
                this.allowEquality = value;

                // Set the error message based on whether or not
                // equality is allowed
                this.ErrorMessage = (value ? lessThanOrEqualToErrorMessage : lessThanErrorMessage);
            }
        }

        public NumericLessThanAttribute(string otherProperty)
            : base(lessThanErrorMessage)
        {
            if (otherProperty == null) { throw new ArgumentNullException("otherProperty"); }
            this.OtherProperty = otherProperty;
        }

        public override string FormatErrorMessage(string name)
        {
            return String.Format(CultureInfo.CurrentCulture, ErrorMessageString, name, this.OtherProperty);
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            PropertyInfo otherPropertyInfo = validationContext.ObjectType.GetProperty(OtherProperty);

            if (otherPropertyInfo == null)
            {
                return new ValidationResult(String.Format(CultureInfo.CurrentCulture, "Could not find a property named {0}.", OtherProperty));
            }

            object otherPropertyValue = otherPropertyInfo.GetValue(validationContext.ObjectInstance, null);

            if (otherPropertyValue == null)
            {
                return null;
            }

            if (value == null)
            {
                return null;
            }

            decimal decValue;
            decimal decOtherPropertyValue;

            // Check to ensure the validating property is numeric
            if (!decimal.TryParse(value.ToString(), out decValue))
            {
                return new ValidationResult(String.Format(CultureInfo.CurrentCulture, "{0} is not a numeric value.", validationContext.DisplayName));
            }

            // Check to ensure the other property is numeric
            if (!decimal.TryParse(otherPropertyValue.ToString(), out decOtherPropertyValue))
            {
                return new ValidationResult(String.Format(CultureInfo.CurrentCulture, "{0} is not a numeric value.", OtherProperty));
            }

            // Check for equality
            if (AllowEquality && decValue == decOtherPropertyValue)
            {
                return null;
            }
            // Check to see if the value is greater than the other property value
            else if (decValue > decOtherPropertyValue)
            {
                return new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
            }
            return null;
        }

        public static string FormatPropertyForClientValidation(string property)
        {
            if (property == null)
            {
                throw new ArgumentException("Value cannot be null or empty.", "property");
            }
            return "*." + property;
        }
    }

    public class DateLessThanAttribute : ValidationAttribute
    {
        private const string lessThanErrorMessage = "{0} must be less than {1}.";
        private const string lessThanOrEqualToErrorMessage = "{0} must be less than or equal to {1}.";

        public string OtherProperty { get; private set; }

        private bool allowEquality;

        public bool AllowEquality
        {
            get { return this.allowEquality; }
            set
            {
                this.allowEquality = value;

                // Set the error message based on whether or not
                // equality is allowed
                this.ErrorMessage = (value ? lessThanOrEqualToErrorMessage : lessThanErrorMessage);
            }
        }

        public DateLessThanAttribute(string otherProperty)
            : base(lessThanErrorMessage)
        {
            if (otherProperty == null) { throw new ArgumentNullException("otherProperty"); }
            this.OtherProperty = otherProperty;
        }

        public override string FormatErrorMessage(string name)
        {
            return String.Format(CultureInfo.CurrentCulture, ErrorMessageString, name, this.OtherProperty);
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            PropertyInfo otherPropertyInfo = validationContext.ObjectType.GetProperty(OtherProperty);

            if (otherPropertyInfo == null)
            {
                return new ValidationResult(String.Format(CultureInfo.CurrentCulture, "Could not find a property named {0}.", OtherProperty));
            }

            object otherPropertyValue = otherPropertyInfo.GetValue(validationContext.ObjectInstance, null);


            if (otherPropertyValue == null)
            {
                return null;
            }

            DateTime decValue;
            DateTime decOtherPropertyValue;


            // Check to ensure the validating property is numeric
            if (!DateTime.TryParse(value.ToString(), out decValue))
            {
                return new ValidationResult(String.Format(CultureInfo.CurrentCulture, "{0} is not a numeric value.", validationContext.DisplayName));
            }

            // Check to ensure the other property is numeric
            if (!DateTime.TryParse(otherPropertyValue.ToString(), out decOtherPropertyValue))
            {
                return new ValidationResult(String.Format(CultureInfo.CurrentCulture, "{0} is not a numeric value.", OtherProperty));
            }

            // Check for equality
            if (AllowEquality && decValue == decOtherPropertyValue)
            {
                return null;
            }
            // Check to see if the value is greater than the other property value
            else if (decValue > decOtherPropertyValue)
            {
                return new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
            }

            return null;
        }

        public static string FormatPropertyForClientValidation(string property)
        {
            if (property == null)
            {
                throw new ArgumentException("Value cannot be null or empty.", "property");
            }
            return "*." + property;
        }


    }

    public class IfMaxValueAttribute : ValidationAttribute
    {
        private String PropertyName { get; set; }
        private string MainValue { get; set; }
        private Object DesiredValue { get; set; }

        public IfMaxValueAttribute(String propertyName, Object desiredvalue, string MainValue)
        {
            this.PropertyName = propertyName;
            this.DesiredValue = desiredvalue;
            this.MainValue = MainValue;
        }

        protected override ValidationResult IsValid(object value, ValidationContext context)
        {
            Object instance = context.ObjectInstance;
            Type type = instance.GetType();
            Object proprtyvalue = type.GetProperty(PropertyName).GetValue(instance, null);
            if (value != null && proprtyvalue.ToString() == DesiredValue.ToString() && value.ToString() != MainValue)
            {
                return new ValidationResult(ErrorMessage);
            }
            return ValidationResult.Success;
        }
    }

    public class MinLengthOrNullAttribute : ValidationAttribute
    {
        public int MinLength { get; set; }

        public MinLengthOrNullAttribute(int minLength)
        {
            MinLength = minLength;
        }

        public override Boolean IsValid(Object value)
        {
            return value == null || (value as string).Length == MinLength;
        }
    }

    public class CheckDateRangeAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            DateTime dt = Convert.ToDateTime(value);
            DateTime current = DateTime.UtcNow + TimeSpan.Parse("05:30:00");
            string date = current.ToString("dd/MM/yyyy").Replace('-', '/');
            current = Convert.ToDateTime(date);

            if (dt >= current)
            {
                return ValidationResult.Success;
            }

            return new ValidationResult(ErrorMessage ?? "Make sure your date is >= than today");
        }
    }

}
