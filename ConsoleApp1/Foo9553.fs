namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9553 =
    | Foo of Foo9552
    | Bar

[<RequireQualifiedAccess>]
module Foo9553 =
    let foo: Foo9553 = Foo9553.Foo Foo9552.foo

    let tryGetFoo (foo: Foo9553) : Foo9552 option =
        match foo with
        | Foo9553.Foo foo -> Some foo
        | Foo9553.Bar -> None
