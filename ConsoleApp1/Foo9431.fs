namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9431 =
    | Foo of Foo9430
    | Bar

[<RequireQualifiedAccess>]
module Foo9431 =
    let foo: Foo9431 = Foo9431.Foo Foo9430.foo

    let tryGetFoo (foo: Foo9431) : Foo9430 option =
        match foo with
        | Foo9431.Foo foo -> Some foo
        | Foo9431.Bar -> None
