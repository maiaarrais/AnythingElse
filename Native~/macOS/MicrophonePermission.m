#import <AVFoundation/AVFoundation.h>
#import <Foundation/Foundation.h>

// Called on Unity's main thread. The OS owns the prompt and stores the choice.
__attribute__((visibility("default"))) int AEMicrophoneAuthorizationStatus(void) {
    if (![[NSBundle mainBundle] objectForInfoDictionaryKey:@"NSMicrophoneUsageDescription"])
        return -1;
    return (int)[AVCaptureDevice authorizationStatusForMediaType:AVMediaTypeAudio];
}
__attribute__((visibility("default"))) void AERequestMicrophoneAuthorization(void) {
    if (AEMicrophoneAuthorizationStatus() == AVAuthorizationStatusNotDetermined)
        [AVCaptureDevice requestAccessForMediaType:AVMediaTypeAudio completionHandler:^(BOOL granted) {
            // Unity polls authorizationStatus; no managed callback crosses threads.
        }];
}
