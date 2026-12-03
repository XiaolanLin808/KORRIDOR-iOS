// Light haptic tick for the on-screen touch buttons (UIImpactFeedbackGenerator).
// Unity's Handheld.Vibrate() is a long buzz, unsuitable for button presses.
#import <UIKit/UIKit.h>

extern "C" void KorridorHapticTap(int style)
{
    UIImpactFeedbackStyle s = style >= 2 ? UIImpactFeedbackStyleHeavy
                            : style == 1 ? UIImpactFeedbackStyleMedium
                                         : UIImpactFeedbackStyleLight;
    UIImpactFeedbackGenerator *generator = [[UIImpactFeedbackGenerator alloc] initWithStyle:s];
    [generator impactOccurred];
}
