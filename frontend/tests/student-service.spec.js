describe('StudentService',function(){
 var service,backend,base;
 beforeEach(module('studentManagementApp'));
 beforeEach(inject(function(StudentService,$httpBackend,API_BASE_URL){service=StudentService;backend=$httpBackend;base=API_BASE_URL;}));
 afterEach(function(){backend.verifyNoOutstandingExpectation();backend.verifyNoOutstandingRequest();});
 it('handles successful API response',function(){
  var data;backend.expectGET(base+'/students').respond(200,[{id:1,name:'Arun'}]);
  service.getAll().then(function(r){data=r.data;});backend.flush();expect(data[0].name).toBe('Arun');
 });
 it('handles failed API response',function(){
  var status;backend.expectGET(base+'/students').respond(500,{message:'Failure'});
  service.getAll().catch(function(r){status=r.status;});backend.flush();expect(status).toBe(500);
 });
});
