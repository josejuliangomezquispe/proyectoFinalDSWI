$.validator.methods.number = function (value, element) {
    value = floatValue(value);
    //retornamos
    return this.optional(element) || !isNaN(value);
}  //fin


$validator.methods.range = function (value, element, param) {
    value = floatValue(value);
    //retornamos
    return this.optional(element) || (value => param[0] && value <= param[1]);
}  //fin....

function floatvalue(value) {
    return parseFloat(value.replace(",", "."));
}