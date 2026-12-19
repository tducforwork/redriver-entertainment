// Điểm vào script của giao diện. Module chép nguyên văn từ redriverco (commit d8fdd6e); module riêng của website sự kiện
// thêm ở dưới. Nội dung trang vẫn đọc được khi script không chạy.
import { initAnchors } from "./anchors";
import { initCopy } from "./copy";
import { initCountdowns } from "./countdown";
import { initDrawer } from "./drawer";
import { initHeader } from "./header";
import { initHome } from "./home";
import { initGalleries } from "./lightbox";
import { initMap } from "./map";
import { initMegaMenu } from "./mega";
import { initMotion } from "./motion";
import { initVideos } from "./video";

document.documentElement.classList.add("js");
initHeader();
initMegaMenu();
initDrawer();
initGalleries();
initVideos();
initHome();
initAnchors();
initCopy();
initMap();
initMotion();
initCountdowns();
