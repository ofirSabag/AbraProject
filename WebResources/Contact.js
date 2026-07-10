(function (contact, common) {

    contact.OnLoad = function (executionContext) {
        debugger;
        common.setFormContext(executionContext);

        contact.getLinkedLeads();
    }

    contact.getLinkedLeads = function () {
        var id = common.getCurrentRecordId();
        var query = `?$select=os_p_sector&$filter=_parentcontactid_value eq ${id}`;

        common.retrieveMultipleRecords("lead", query).then(
            function (response) {
                if (response && response.entities && response.entities.length > 0) {
                    var sector = response.entities[0]["os_p_sector@OData.Community.Display.V1.FormattedValue"];
                    alert(`שים לב - לאיש קשר זה קיימת הפנייה מקושרת ממגזר ${sector}`)
                }
                else {
                    return;
                }
            },
            function (error) {
                console.error(error.message);
            }
        );
    }
})(window.contact = window.contact || {}, window.common)