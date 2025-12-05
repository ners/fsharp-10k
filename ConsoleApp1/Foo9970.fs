namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9970 =
    | Foo of Foo9969
    | Bar

[<RequireQualifiedAccess>]
module Foo9970 =
    let foo: Foo9970 = Foo9970.Foo Foo9969.foo

    let tryGetFoo (foo: Foo9970) : Foo9969 option =
        match foo with
        | Foo9970.Foo foo -> Some foo
        | Foo9970.Bar -> None
