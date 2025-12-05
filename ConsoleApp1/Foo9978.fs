namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9978 =
    | Foo of Foo9977
    | Bar

[<RequireQualifiedAccess>]
module Foo9978 =
    let foo: Foo9978 = Foo9978.Foo Foo9977.foo

    let tryGetFoo (foo: Foo9978) : Foo9977 option =
        match foo with
        | Foo9978.Foo foo -> Some foo
        | Foo9978.Bar -> None
