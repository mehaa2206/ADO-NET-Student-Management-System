(function () {
'use strict';
angular.module('studentManagementApp', [])
.constant('API_BASE_URL', 'https://localhost:44390/api')
.factory('AuthStore', function ($window) {
  var tk='sms_token', uk='sms_user';
  return {
    getToken:function(){return $window.localStorage.getItem(tk);},
    getUser:function(){var v=$window.localStorage.getItem(uk);return v?JSON.parse(v):null;},
    setSession:function(token,user){$window.localStorage.setItem(tk,token);$window.localStorage.setItem(uk,JSON.stringify(user));},
    clear:function(){$window.localStorage.removeItem(tk);$window.localStorage.removeItem(uk);}
  };
})
.factory('JwtInterceptor', function(AuthStore) {
  return { request:function(config) {
    var token=AuthStore.getToken();
    if(token){config.headers=config.headers||{};config.headers.Authorization='Bearer '+token;}
    return config;
  }};
})
.config(function($httpProvider){$httpProvider.interceptors.push('JwtInterceptor');});
})();
