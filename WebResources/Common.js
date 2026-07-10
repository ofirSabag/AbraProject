(function (common) {

    common.formContext = null;

    common.setFormContext = function (executionContext) {
        common.formContext = executionContext.getFormContext();
    };

    common.getAttribute = function (logicalName) {
        return common.formContext.getAttribute(logicalName);
    };

    common.getControl = function (logicalName) {
        return common.formContext.getControl(logicalName);
    };

    common.getValue = function (logicalName) {
        var attribute = common.getAttribute(logicalName);
        return attribute ? attribute.getValue() : null;
    };

    common.setValue = function (logicalName, value) {
        var attribute = common.getAttribute(logicalName);

        if (attribute) {
            attribute.setValue(value);
        }
    };

    common.setRequired = function (logicalName, level) {
        var attribute = common.getAttribute(logicalName);

        if (attribute) {
            attribute.setRequiredLevel(level);
        }
    };

    common.setVisible = function (logicalName, visible) {
        var control = common.getControl(logicalName);

        if (control) {
            control.setVisible(visible);
        }
    };

    common.setDisabled = function (logicalName, disabled) {
        var control = common.getControl(logicalName);

        if (control) {
            control.setDisabled(disabled);
        }
    };

    common.retrieveMultipleRecords = function (entityName, queryOptions) {

        return Xrm.WebApi.retrieveMultipleRecords(entityName, queryOptions);
    };

    common.getCurrentRecordId = function () {

        return common.formContext.data.entity
            .getId()
            .replace(/[{}]/g, "");
    };

})(window.common = window.common || {});