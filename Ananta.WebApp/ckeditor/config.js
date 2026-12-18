/**
 * @license Copyright (c) 2003-2016, CKSource - Frederico Knabben. All rights reserved.
 * For licensing, see LICENSE.md or http://ckeditor.com/license
 */

CKEDITOR.editorConfig = function( config ) {
	// Define changes to default configuration here. For example:
	// config.language = 'fr';
    // config.uiColor = '#AADC6E';
    var currUrl = window.location.href.toLowerCase();
    //if (currUrl.endsWith('agenda/addedit')) {
    //    config.height = 300;
    //}
    //else
    config.height = 200;
    config.enterMode = CKEDITOR.ENTER_BR;
    config.scayt_autoStartup = true;
    config.filebrowserImageUploadUrl = '/ckeditor/UploadImage.ashx';
    config.toolbarCanCollapse = true;
    config.disableNativeSpellChecker = false;
    config.browserContextMenuOnCtrl = true;
    config.extraPlugins = 'timestamp';
    config.allowedContent = true;
    config.toolbar = 'MyToolbar';
};
