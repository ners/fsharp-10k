namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9739 =
    | Foo of Foo9738
    | Bar

[<RequireQualifiedAccess>]
module Foo9739 =
    let foo: Foo9739 = Foo9739.Foo Foo9738.foo

    let tryGetFoo (foo: Foo9739) : Foo9738 option =
        match foo with
        | Foo9739.Foo foo -> Some foo
        | Foo9739.Bar -> None
