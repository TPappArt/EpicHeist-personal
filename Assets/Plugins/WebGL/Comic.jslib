// The comics of the web page, see Assets/WebGLTemplates/EpicHeist/comic.js.
// On a page without them there is nothing to wait for.
mergeInto(LibraryManager.library, {
  ComicPrepare: function (name) {
    if (window.EpicHeistComic) window.EpicHeistComic.prepare(UTF8ToString(name));
  },
  ComicPlay: function (name) {
    if (window.EpicHeistComic) window.EpicHeistComic.play(UTF8ToString(name));
  },
  ComicIsDone: function () {
    return !window.EpicHeistComic || window.EpicHeistComic.isDone() ? 1 : 0;
  }
});
