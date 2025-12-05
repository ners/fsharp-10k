namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9968 =
    | Foo of Foo9967
    | Bar

[<RequireQualifiedAccess>]
module Foo9968 =
    let foo: Foo9968 = Foo9968.Foo Foo9967.foo

    let tryGetFoo (foo: Foo9968) : Foo9967 option =
        match foo with
        | Foo9968.Foo foo -> Some foo
        | Foo9968.Bar -> None
