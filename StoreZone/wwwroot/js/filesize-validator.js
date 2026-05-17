$.validator.addMethod('filesize', function (value, element, param) {
    if (this.optional(element)) return true;

    return element.files[0].size <= param;
});