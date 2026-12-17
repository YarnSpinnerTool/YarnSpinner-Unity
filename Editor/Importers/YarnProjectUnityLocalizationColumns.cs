
#if USE_UNITY_LOCALIZATION

#nullable enable

namespace Yarn.Unity.UnityLocalization.Editor
{
    using UnityEditor.Localization;
    using UnityEditor.Localization.Plugins.Google.Columns;
    using UnityEngine.Localization;
    using UnityEngine.Localization.Tables;
    using Yarn.Unity.UnityLocalization;

    /// <summary>
    /// A custom column that stores per-line Yarn Spinner metadata in Google Sheets.
    /// </summary>
    [DisplayName("Yarn Spinner Line Metadata Column")]
    public class LineMetadataColumn : KeyMetadataColumn<LineMetadata>
    {
        public override PushFields PushFields => PushFields.Value;

        public override void PullMetadata(SharedTableData.SharedTableEntry keyEntry, LineMetadata metadata, string cellValue, string cellNote)
        {
            if (metadata == null)
            {
                // The entry doesn't already have any Line Metadata (somehow), so we'll create some and add it to the entry
                metadata = new LineMetadata();
                keyEntry.Metadata.AddMetadata(metadata);
            }

            metadata.UpdateFromString(cellValue);
        }

        public override void PushHeader(StringTableCollection collection, out string header, out string headerNote)
        {
            header = "Yarn Spinner Data (Do Not Localise)";
            headerNote = "This column contains information used by Yarn Spinner. Don't translate or edit it.";
        }

        public override void PushMetadata(LineMetadata metadata, out string value, out string note)
        {
            value = metadata.GetStringValue();
            note = string.Empty;
        }
    }
}

#endif
