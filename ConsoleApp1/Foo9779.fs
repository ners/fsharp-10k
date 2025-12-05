namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9779 =
    | Foo of Foo9778
    | Bar

[<RequireQualifiedAccess>]
module Foo9779 =
    let foo: Foo9779 = Foo9779.Foo Foo9778.foo

    let tryGetFoo (foo: Foo9779) : Foo9778 option =
        match foo with
        | Foo9779.Foo foo -> Some foo
        | Foo9779.Bar -> None
