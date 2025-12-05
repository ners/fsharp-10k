namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9501 =
    | Foo of Foo9500
    | Bar

[<RequireQualifiedAccess>]
module Foo9501 =
    let foo: Foo9501 = Foo9501.Foo Foo9500.foo

    let tryGetFoo (foo: Foo9501) : Foo9500 option =
        match foo with
        | Foo9501.Foo foo -> Some foo
        | Foo9501.Bar -> None
