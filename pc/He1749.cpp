#include <fdk-aac/aacenc_lib.h>
#include <cstdio>
#include <cstdlib>
#include <vector>
#include <fcntl.h>
#include <io.h>
int main(int argc,char** argv){
 if(argc!=3)return 2; int aot=atoi(argv[1]), rate=atoi(argv[2]);
 if(aot!=5&&aot!=29)return 2;
 _setmode(_fileno(stdin),_O_BINARY); _setmode(_fileno(stdout),_O_BINARY);
 HANDLE_AACENCODER h=nullptr; if(aacEncOpen(&h,0,2)!=AACENC_OK)return 3;
 auto set=[&](AACENC_PARAM p,UINT v){auto err=aacEncoder_SetParam(h,p,v); if(err!=AACENC_OK) fprintf(stderr,"FDK set param=0x%x value=%u error=0x%x\n",unsigned(p),v,unsigned(err)); return err==AACENC_OK;};
 if(!set(AACENC_AOT,aot)||!set(AACENC_SAMPLERATE,44100)||!set(AACENC_CHANNELMODE,MODE_2)||!set(AACENC_BITRATE,rate)||!set(AACENC_TRANSMUX,TT_MP4_ADTS)||!set(AACENC_SIGNALING_MODE,0)||!set(AACENC_BITRATEMODE,0))return 4;
 auto init=aacEncEncode(h,nullptr,nullptr,nullptr,nullptr); if(init!=AACENC_OK){fprintf(stderr,"FDK init error=0x%x AOT=%d bitrate=%d sampleRate=44100 channels=2\n",unsigned(init),aot,rate); aacEncClose(&h); return 4;}
 AACENC_InfoStruct info{}; if(aacEncInfo(h,&info)!=AACENC_OK)return 5;
 std::vector<INT_PCM> pcm(info.frameLength*2); std::vector<unsigned char> out(16384);
 for(;;){size_t n=fread(pcm.data(),sizeof(INT_PCM),pcm.size(),stdin); if(n==0)break; if(n!=pcm.size())break;
 void* inptr=pcm.data(); void* outptr=out.data(); int iid=IN_AUDIO_DATA,oid=OUT_BITSTREAM_DATA,isz=int(n*sizeof(INT_PCM)),osz=int(out.size()),iel=sizeof(INT_PCM),oel=1;
 AACENC_BufDesc in{1,&inptr,&iid,&isz,&iel}, output{1,&outptr,&oid,&osz,&oel}; AACENC_InArgs ia{}; ia.numInSamples=int(n); AACENC_OutArgs oa{};
 if(aacEncEncode(h,&in,&output,&ia,&oa)!=AACENC_OK)return 6;
 if(oa.numOutBytes && fwrite(out.data(),1,oa.numOutBytes,stdout)!=size_t(oa.numOutBytes))return 7; fflush(stdout);
 } aacEncClose(&h); return 0;
}
