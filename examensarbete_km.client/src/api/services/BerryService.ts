/* generated using openapi-typescript-codegen -- do not edit */
/* istanbul ignore file */
/* tslint:disable */
/* eslint-disable */
import type { BerryGeoJsonDto } from '../models/BerryGeoJsonDto';
import type { BerryLocationDto } from '../models/BerryLocationDto';
import type { BerryLocationToCreateDto } from '../models/BerryLocationToCreateDto';
import type { BerryQuantityDto } from '../models/BerryQuantityDto';
import type { BerryTypeDto } from '../models/BerryTypeDto';
import type { CancelablePromise } from '../core/CancelablePromise';
import { OpenAPI } from '../core/OpenAPI';
import { request as __request } from '../core/request';
export class BerryService {
    /**
     * @returns BerryTypeDto OK
     * @throws ApiError
     */
    public static getApiBerryGetBerryTypes(): CancelablePromise<Array<BerryTypeDto>> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Berry/GetBerryTypes',
        });
    }
    /**
     * @returns BerryQuantityDto OK
     * @throws ApiError
     */
    public static getApiBerryGetBerryQuantityTypes(): CancelablePromise<Array<BerryQuantityDto>> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Berry/GetBerryQuantityTypes',
        });
    }
    /**
     * @param requestBody
     * @returns any OK
     * @throws ApiError
     */
    public static postApiBerryAddNewBerryLocation(
        requestBody: BerryLocationToCreateDto,
    ): CancelablePromise<any> {
        return __request(OpenAPI, {
            method: 'POST',
            url: '/api/Berry/AddNewBerryLocation',
            body: requestBody,
            mediaType: 'application/json',
        });
    }
    /**
     * @param userId
     * @returns BerryGeoJsonDto OK
     * @throws ApiError
     */
    public static getApiBerryFeaturesUser(
        userId: number | string,
    ): CancelablePromise<Array<BerryGeoJsonDto>> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Berry/features/user/{userId}',
            path: {
                'userId': userId,
            },
        });
    }
    /**
     * @param userId
     * @returns BerryLocationDto OK
     * @throws ApiError
     */
    public static getApiBerryGetBerryLocationsForUser(
        userId?: number | string,
    ): CancelablePromise<Array<BerryLocationDto>> {
        return __request(OpenAPI, {
            method: 'GET',
            url: '/api/Berry/GetBerryLocationsForUser',
            query: {
                'userId': userId,
            },
        });
    }
    /**
     * @param berryLocationId
     * @param userId
     * @returns boolean OK
     * @throws ApiError
     */
    public static deleteApiBerryDeleteBerryLocation(
        berryLocationId?: number | string,
        userId?: number | string,
    ): CancelablePromise<boolean> {
        return __request(OpenAPI, {
            method: 'DELETE',
            url: '/api/Berry/DeleteBerryLocation',
            query: {
                'berryLocationId': berryLocationId,
                'userId': userId,
            },
        });
    }
    /**
     * @param requestBody
     * @param userId
     * @returns BerryLocationDto OK
     * @throws ApiError
     */
    public static putApiBerryUpdateBerryLocation(
        requestBody: BerryLocationDto,
        userId?: number | string,
    ): CancelablePromise<BerryLocationDto> {
        return __request(OpenAPI, {
            method: 'PUT',
            url: '/api/Berry/UpdateBerryLocation',
            query: {
                'userId': userId,
            },
            body: requestBody,
            mediaType: 'application/json',
        });
    }
}
