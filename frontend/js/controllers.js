(function(){
'use strict';
angular.module('studentManagementApp')
.controller('AppController',function(AuthStore,AuthService){
 var vm=this;vm.isLoggedIn=function(){return !!AuthStore.getToken();};
 vm.currentUser=function(){return AuthStore.getUser()||{};};vm.logout=function(){AuthService.logout();};
})
.controller('AuthController',function(AuthService){
 var vm=this;vm.mode='login';vm.loginData={};vm.registerData={designation:'Student'};vm.message='';vm.error='';
 vm.login=function(){vm.error='';AuthService.login(vm.loginData).then(function(){window.location.reload();})
 .catch(function(r){vm.error=r.data&&r.data.message?r.data.message:'Login failed.';});};
 vm.register=function(){vm.error='';var data=angular.copy(vm.registerData);
 if(data.dateOfBirth instanceof Date)data.dateOfBirth=data.dateOfBirth.toISOString();
 AuthService.register(data).then(function(){vm.message='Registered. Please log in.';vm.mode='login';})
 .catch(function(r){vm.error=r.data&&r.data.message?r.data.message:'Registration failed.';});};
})
.controller('StudentController',function(StudentService,AuthStore){
 var vm=this;vm.items=[];vm.loading=false;vm.formVisible=false;vm.form={};vm.editingId=null;vm.message='';vm.error='';
 vm.isTeacher=function(){var u=AuthStore.getUser();return !!u&&u.role==='Teacher';};
 vm.load=function(){vm.loading=true;vm.error='';StudentService.getAll().then(function(r){vm.items=r.data;})
 .catch(function(){vm.error='Unable to load student records.';}).finally(function(){vm.loading=false;});};
 vm.showForm=function(){if(!vm.isTeacher())return;vm.form={};vm.editingId=null;vm.formVisible=true;};
 vm.edit=function(s){if(!vm.isTeacher())return;vm.editingId=s.id;vm.form={name:s.name,email:s.email,dateOfBirth:new Date(s.dateOfBirth)};vm.formVisible=true;};
 vm.cancel=function(){vm.formVisible=false;vm.editingId=null;vm.form={};};
 vm.save=function(){if(!vm.isTeacher())return;var data=angular.copy(vm.form);
 if(data.dateOfBirth instanceof Date)data.dateOfBirth=data.dateOfBirth.toISOString();
 var req=vm.editingId?StudentService.update(vm.editingId,data):StudentService.create(data);
 req.then(function(){vm.message='Saved successfully.';vm.cancel();vm.load();})
 .catch(function(r){vm.error=r.data&&r.data.message?r.data.message:'Unable to save student.';});};
 vm.remove=function(id){if(!vm.isTeacher()||!window.confirm('Delete this student?'))return;
 StudentService.remove(id).then(function(){vm.message='Deleted successfully.';vm.load();})
 .catch(function(){vm.error='Unable to delete student.';});};
 vm.load();
});
})();
