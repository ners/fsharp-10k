namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9424 =
    | Foo of Foo9423
    | Bar

[<RequireQualifiedAccess>]
module Foo9424 =
    let foo: Foo9424 = Foo9424.Foo Foo9423.foo

    let tryGetFoo (foo: Foo9424) : Foo9423 option =
        match foo with
        | Foo9424.Foo foo -> Some foo
        | Foo9424.Bar -> None
