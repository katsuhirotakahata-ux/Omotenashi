/** 
* @class 共通関数を定義したクラスです。
*/
var Common = {};


Common.windowResize = function () {

    resizeTo(1340, 1060);
};
/** 
* Ajax Post処理
* @param {string} url アクション(コントローラのメソッド)のURL
* @param {object} data アクション(コントローラのメソッド)に渡すパラメータ
* @return {void}
*/
Common.executePost = function (url, data) {

    $("#divLoadingIcon").show();

    var jqXHR = $.ajax({
        type: "POST",
        cache: false,
        url: url,
        data: data,
        traditional: true
    })
    //成功/失敗時の後処理
    .always(function (XMLHttpRequest, textStatus) {
        $("#divLoadingIcon").hide();
    });

    return jqXHR;
};