//--------------------------Satinizado del html-------------------------------------//
function encodeHTML(code) {
    const regex = /^[0-9]*$/;
    const onlyNumbers = regex.test(code);

    if (code === true || code === false) {
        return code;
    } else {
        if (onlyNumbers == false) {
            return code.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;').replace(/'/g, '&#x27;');
        }
    }
    return code
}


//--------------------------------Metodos de extencion de Jquery para quitar vulnerabilidades-----------------//
$.fn.attrGS = function (attributeName, value) {
    if (attributeName != null && value != null) return this.attr(attributeName, value);
    if (attributeName != undefined) return this.attr(attributeName);
};
$.fn.htmlGS = function (codeHTML) {
    if (codeHTML === undefined) return this.html(); if (codeHTML != undefined) this.html(codeHTML);
};
//---------------------------------------------------------------------------------------------------------------
function removeWhiteSpace(text) {
    const regex = /^[0-9]*$/;
    const onlyNumbers = regex.test(text);
    if (onlyNumbers == false) {
        text = encodeHTML(text);
        return text.replace(/^\s+|\s+$/gm, '');
    }
}
function newWindowOpenerSafe(untrustedURL) {
    var newWindow = window.open();
    newWindow.opener = null; newWindow.location = untrustedURL;
}