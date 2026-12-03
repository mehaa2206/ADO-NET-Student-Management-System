(function(){
'use strict';
angular.module('studentManagementApp')
.factory('AuthService',function($http,API_BASE_URL,AuthStore){
 return {
  login:function(data){return $http.post(API_BASE_URL+'/auth/login',data).then(function(r){AuthStore.setSession(r.data.token,r.data.user);return r.data;});},
  register:function(data){return $http.post(API_BASE_URL+'/auth/register',data);},
  logout:function(){AuthStore.clear();}
 };
})
.factory('StudentService',function($http,API_BASE_URL){
 return {
  getAll:function(){return $http.get(API_BASE_URL+'/students');},
  getById:function(id){return $http.get(API_BASE_URL+'/students/'+id);},
  create:function(s){return $http.post(API_BASE_URL+'/students',s);},
  update:function(id,s){return $http.put(API_BASE_URL+'/students/'+id,s);},
  remove:function(id){return $http.delete(API_BASE_URL+'/students/'+id);}
 };
});
})();
