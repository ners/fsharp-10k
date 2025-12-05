namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9502 =
    | Foo of Foo9501
    | Bar

[<RequireQualifiedAccess>]
module Foo9502 =
    let foo: Foo9502 = Foo9502.Foo Foo9501.foo

    let tryGetFoo (foo: Foo9502) : Foo9501 option =
        match foo with
        | Foo9502.Foo foo -> Some foo
        | Foo9502.Bar -> None
