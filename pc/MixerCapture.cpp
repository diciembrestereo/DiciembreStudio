#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <mmdeviceapi.h>
#include <audioclient.h>
#include <audioclientactivationparams.h>
#include <propidl.h>
#include <wrl.h>
#include <cstdio>
#include <cstdlib>
#include <io.h>
#include <fcntl.h>
using namespace Microsoft::WRL;
class Completion : public RuntimeClass<RuntimeClassFlags<ClassicCom>, FtmBase, IActivateAudioInterfaceCompletionHandler> {
public:
    HANDLE done=CreateEventW(nullptr,TRUE,FALSE,nullptr);
    HRESULT result=E_FAIL;
    ComPtr<IAudioClient> client;
    ~Completion(){if(done)CloseHandle(done);}
    STDMETHOD(ActivateCompleted)(IActivateAudioInterfaceAsyncOperation* op) override {
        ComPtr<IUnknown> unk; HRESULT activation=E_FAIL;
        result=op->GetActivateResult(&activation,unk.GetAddressOf());
        if(SUCCEEDED(result))result=activation;
        if(SUCCEEDED(result))result=unk.As(&client);
        SetEvent(done); return S_OK;
    }
};
static int fail(const char* where,HRESULT hr){fprintf(stderr,"ERROR %s 0x%08lx\n",where,(unsigned long)hr);fflush(stderr);return 1;}
int main(int argc,char** argv){
    if(argc!=2)return fail("PID",E_INVALIDARG);
    DWORD pid=strtoul(argv[1],nullptr,10); if(!pid)return fail("PID",E_INVALIDARG);
    HRESULT hr=CoInitializeEx(nullptr,COINIT_MULTITHREADED);if(FAILED(hr))return fail("COM",hr);
    _setmode(_fileno(stdout),_O_BINARY);
    setvbuf(stdout,nullptr,_IONBF,0);
    AUDIOCLIENT_ACTIVATION_PARAMS params{};
    params.ActivationType=AUDIOCLIENT_ACTIVATION_TYPE_PROCESS_LOOPBACK;
    params.ProcessLoopbackParams.TargetProcessId=pid;
    params.ProcessLoopbackParams.ProcessLoopbackMode=PROCESS_LOOPBACK_MODE_INCLUDE_TARGET_PROCESS_TREE;
    PROPVARIANT prop{};prop.vt=VT_BLOB;prop.blob.cbSize=sizeof(params);prop.blob.pBlobData=reinterpret_cast<BYTE*>(&params);
    auto cb=Make<Completion>(); if(!cb||!cb->done)return fail("evento",E_FAIL);
    ComPtr<IActivateAudioInterfaceAsyncOperation> op;
    hr=ActivateAudioInterfaceAsync(VIRTUAL_AUDIO_DEVICE_PROCESS_LOOPBACK,__uuidof(IAudioClient),&prop,cb.Get(),op.GetAddressOf());
    if(FAILED(hr))return fail("activar",hr);
    if(WaitForSingleObject(cb->done,5000)!=WAIT_OBJECT_0)return fail("espera",E_FAIL);
    if(FAILED(cb->result))return fail("cliente",cb->result);
    auto client=cb->client;
    WAVEFORMATEX fmt{};fmt.wFormatTag=WAVE_FORMAT_PCM;fmt.nChannels=2;fmt.nSamplesPerSec=44100;fmt.wBitsPerSample=16;fmt.nBlockAlign=4;fmt.nAvgBytesPerSec=176400;
    hr=client->Initialize(AUDCLNT_SHAREMODE_SHARED,AUDCLNT_STREAMFLAGS_LOOPBACK|AUDCLNT_STREAMFLAGS_EVENTCALLBACK|AUDCLNT_STREAMFLAGS_AUTOCONVERTPCM,0,0,&fmt,nullptr);
    if(FAILED(hr))return fail("Initialize",hr);
    HANDLE event=CreateEventW(nullptr,FALSE,FALSE,nullptr);if(!event)return fail("evento audio",E_FAIL);
    hr=client->SetEventHandle(event);if(FAILED(hr))return fail("SetEventHandle",hr);
    ComPtr<IAudioCaptureClient> cap;hr=client->GetService(IID_PPV_ARGS(cap.GetAddressOf()));if(FAILED(hr))return fail("GetService",hr);
    hr=client->Start();if(FAILED(hr))return fail("Start",hr);
    fprintf(stderr,"READY\n");fflush(stderr);
    BYTE zero[4096]{};
    for(;;){
        WaitForSingleObject(event,100);
        UINT32 frames=0;hr=cap->GetNextPacketSize(&frames);if(FAILED(hr))break;
        while(frames){
            BYTE* data=nullptr;DWORD flags=0;UINT32 n=0;
            hr=cap->GetBuffer(&data,&n,&flags,nullptr,nullptr);if(FAILED(hr))return fail("GetBuffer",hr);
            size_t bytes=size_t(n)*4;bool ok=true;
            if((flags&AUDCLNT_BUFFERFLAGS_SILENT)||!data){while(bytes){size_t chunk=bytes>sizeof(zero)?sizeof(zero):bytes;if(fwrite(zero,1,chunk,stdout)!=chunk){ok=false;break;}bytes-=chunk;}}
            else ok=fwrite(data,1,bytes,stdout)==bytes;
            cap->ReleaseBuffer(n);if(!ok)return 0;
            hr=cap->GetNextPacketSize(&frames);if(FAILED(hr))return fail("packet",hr);
        }
    }
    client->Stop();CloseHandle(event);return fail("captura",hr);
}
