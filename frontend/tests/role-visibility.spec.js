describe('StudentController role-based UI',function(){
 var controller,root,store;
 beforeEach(module('studentManagementApp'));
 beforeEach(inject(function($controller,$rootScope,AuthStore){controller=$controller;root=$rootScope;store=AuthStore;}));
 it('exposes teacher controls to Teacher role',function(){
  store.setSession('token',{id:1,name:'Teacher',role:'Teacher'});
  var vm=controller('StudentController',{$scope:root.$new()});expect(vm.isTeacher()).toBe(true);
 });
 it('does not expose teacher controls to Student role',function(){
  store.setSession('token',{id:2,name:'Student',role:'Student'});
  var vm=controller('StudentController',{$scope:root.$new()});expect(vm.isTeacher()).toBe(false);
 });
});
