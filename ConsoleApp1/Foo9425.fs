namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9425 =
    | Foo of Foo9424
    | Bar

[<RequireQualifiedAccess>]
module Foo9425 =
    let foo: Foo9425 = Foo9425.Foo Foo9424.foo

    let tryGetFoo (foo: Foo9425) : Foo9424 option =
        match foo with
        | Foo9425.Foo foo -> Some foo
        | Foo9425.Bar -> None
