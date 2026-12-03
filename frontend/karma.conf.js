module.exports = function(config) {
  config.set({
    basePath: '',
    frameworks: ['jasmine'],
    files: [
      'https://ajax.googleapis.com/ajax/libs/angularjs/1.8.3/angular.min.js',
      'https://ajax.googleapis.com/ajax/libs/angularjs/1.8.3/angular-mocks.js',
      'js/app.js', 'js/services.js', 'js/controllers.js', 'tests/**/*.spec.js'
    ],
    reporters: ['progress'], browsers: ['ChromeHeadless'], singleRun: true, autoWatch: false
  });
};
