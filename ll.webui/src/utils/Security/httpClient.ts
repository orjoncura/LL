import {getEnv} from '@/utils/Models/EnvironmentVariables';
import {ApiResponse, ApiError} from '@/utils/Models/Types';
import {GetToken, RemoveToken} from '@/utils/Security/AuthManager';

const api = getEnv().API_URL || '';
const offlineQueueKey = 'offline_request_queue_v1';
const getCachePrefix = 'offline_get_cache_v1:';

type OfflineQueuedRequest = {
    url: string;
    data: string;
    method: 'POST' | 'PUT' | 'PATCH' | 'DELETE';
    createdAt: number;
};

export async function POST<T>(url: string, data: string): Promise<any> {
    return SendWriteRequest<T>('POST', url, data);
}

export async function PUT<T>(url: string, data: string): Promise<any> {
    return SendWriteRequest<T>('PUT', url, data);
}

export async function PATCH<T>(url: string, data: string = ''): Promise<any> {
    return SendWriteRequest<T>('PATCH', url, data);
}

export async function DELETE<T>(url: string, data: string = ''): Promise<any> {
    return SendWriteRequest<T>('DELETE', url, data);
}

async function SendWriteRequest<T>(
    method: OfflineQueuedRequest['method'],
    url: string,
    data: string
): Promise<any> {
    try {
        const response = await fetch(api + url, {
            method,
            headers: GetHeader(),
            body: data || undefined,
        });

        return await HandleApiResponse<T>(response);
    }
    catch (error) {
        // Queue non-auth writes for later sync when app is offline.
        if (ShouldQueueRequest(url) && IsOfflineError(error as ApiError)) {
            QueueOfflineRequest(method, url, data);
        }

        return HandleApiError(error as ApiError);
    }
}

export async function GET<T>(url: string): Promise<any> {
    try {
        const response = await fetch(api + url, {
            method: 'GET',
            headers: GetHeader()
        });

        const output = await HandleApiResponse<T>(response);
        if (response.ok && output != null) {
            localStorage.setItem(GetCacheKey(url), JSON.stringify(output));
        }

        return output;
    }
    catch (error) {
        const cached = localStorage.getItem(GetCacheKey(url));
        if (cached) {
            try {
                return JSON.parse(cached) as T;
            } catch {
                localStorage.removeItem(GetCacheKey(url));
            }
        }

        return HandleApiError(error as ApiError);
    }
}

let audioContext: AudioContext | null = null;

function unlockAudioContext(): AudioContext | null {
    if (typeof window === 'undefined')
        return null;

    const AudioContextCtor = window.AudioContext
    || (window as unknown as { webkitAudioContext?: typeof AudioContext }).webkitAudioContext;

    if (!AudioContextCtor)
        return null;

    if (!audioContext)
        audioContext = new AudioContextCtor();

    if (audioContext.state === 'suspended')
        void audioContext.resume();

    return audioContext;
}

export async function CreateAudio(id: string | undefined) {
    // Resume during the click, before the network request, so a slow response
    // can still play after the user-activation window closes.
    const ctx = unlockAudioContext();

    try {
        const response = await fetch(api + '/Course/StreamAudio?wordId=' + encodeURIComponent(id ?? ''), {
            method: 'POST',
            headers: GetHeader()
        });

        if (!response.ok || !ctx) {
            console.log(`HTTP error! status: ${response.status}`);
            return;
        }

        const bytes = await response.arrayBuffer();
        if (bytes.byteLength === 0)
            return;

        const audioBuffer = await ctx.decodeAudioData(bytes.slice(0));
        const source = ctx.createBufferSource();
        source.buffer = audioBuffer;
        source.connect(ctx.destination);
        source.start(0);
    }
    catch (error) {
        HandleApiError(error as ApiError);
    }
}

function GetHeader(): HeadersInit {
    const headers: Record<string, string> = {
        'Content-Type': 'application/json',
    };

    const token = GetToken();
    if (token)
        headers.Authorization = `Bearer ${token}`;

    return headers;
}

async function HandleApiResponse<T>(response: ApiResponse){

    try {
       if (response.status === 401) {
            RemoveToken();
            location.replace("/");
            return null;
       } else if (!response.ok){
            console.log(`HTTP error! status: ${response.status}`);
            return null;
       }else if(response.ok){
            const contentType = response.headers.get('content-type') ?? '';
            if (contentType.includes('text/plain')) {
                const text = await response.text();
                return text.length > 0 ? text : null;
            }

            return await response.json() as T;
       }
    } catch (e) {
       return null;
    }
}

function HandleApiError(error: ApiError){

    try {
        console.error('Error sending data:', error);

        // Keep users in-app while offline; callers can handle null responses gracefully.
        if (error instanceof Error && (error.message.includes('Connection refused')
            ||  error.message.includes('Failed to fetch'))) {
            return null;
        }
    
        return null;
    } catch (e) {
       return null;
    }
}

function ShouldQueueRequest(url: string): boolean {
    if (url.startsWith('/Security/'))
        return false;

    return true;
}

function IsOfflineError(error: ApiError): boolean {
    if (!(error instanceof Error))
        return false;

    return error.message.includes('Connection refused')
        || error.message.includes('Failed to fetch');
}

function QueueOfflineRequest(method: OfflineQueuedRequest['method'], url: string, data: string): void {
    try {
        const queue = GetQueuedRequests();
        queue.push({ url, data, method, createdAt: Date.now() });
        localStorage.setItem(offlineQueueKey, JSON.stringify(queue));
    } catch {
        // Best-effort queueing only.
    }
}

function GetQueuedRequests(): OfflineQueuedRequest[] {
    try {
        const queueRaw = localStorage.getItem(offlineQueueKey);
        if (!queueRaw) return [];
        const parsed = JSON.parse(queueRaw) as Array<Partial<OfflineQueuedRequest>>;
        return parsed.map((request) => ({
            url: request.url ?? '',
            data: request.data ?? '',
            method: request.method ?? 'POST',
            createdAt: request.createdAt ?? Date.now(),
        }));
    } catch {
        return [];
    }
}

function GetCacheKey(url: string): string {
    return `${getCachePrefix}${url}`;
}

export async function SyncOfflineQueue(): Promise<void> {
    const queue = GetQueuedRequests();
    if (queue.length === 0) return;

    const remaining: OfflineQueuedRequest[] = [];

    for (const request of queue) {
        try {
            const response = await fetch(api + request.url, {
                method: request.method,
                headers: GetHeader(),
                body: request.data || undefined
            });

            if (!response.ok)
                remaining.push(request);
        } catch {
            remaining.push(request);
        }
    }

    localStorage.setItem(offlineQueueKey, JSON.stringify(remaining));
}
