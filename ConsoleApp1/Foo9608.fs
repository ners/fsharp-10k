namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9608 =
    | Foo of Foo9607
    | Bar

[<RequireQualifiedAccess>]
module Foo9608 =
    let foo: Foo9608 = Foo9608.Foo Foo9607.foo

    let tryGetFoo (foo: Foo9608) : Foo9607 option =
        match foo with
        | Foo9608.Foo foo -> Some foo
        | Foo9608.Bar -> None
