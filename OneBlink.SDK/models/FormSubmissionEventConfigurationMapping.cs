using System;
namespace OneBlink.SDK.Model
{

    public class FormSubmissionEventConfigurationMapping
    {
        public string type
        {
            get; set;
        }
        public dynamic value
        {
            get; set;
        }
        public string freshdeskFieldName
        {
            get; set;
        }
        public long civicaCategoryItemNumber
        {
            get; set;
        }
        public string formElementId
        {
            get; set;
        }
        public int? entryNumber
        {
            get; set;
        }
        public bool isDescription
        {
            get; set;
        }
        public FormSubmissionEventConfigurationMappingDependentFieldValue dependentFieldValue
        {
            get; set;
        }
        public string sharepointColumnDefinitionName
        {
            get; set;
        }
        public string replaceableField
        {
            get; set;
        }
        public string goodToGoCustomFieldName
        {
            get; set;
        }
        public string columnName
        {
            get; set;
        }
        public FormSubmissionEventConfigurationMapping mapping
        {
            get; set;
        }
        public string salesforceObjectRecordFieldName
        {
             get; set;
        }
        public string luminMergeTagName
        {
            get; set;
        }
        public string luminFieldName
        {
            get; set;
        }
        public string luminVariableName
        {
            get; set;
        }
        public string font
        {
            get; set;
        }
        public string key
        {
            get; set;
        }
        public string approvalStepLabel
        {
            get; set;
        }
    }
    //Kept here for backwards compatibility, remove with next breaking change.
    public class FormSubmissionEventCivicaElementMapping : FormSubmissionEventConfigurationMapping
    {
    }
}