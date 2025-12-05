namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9430 =
    | Foo of Foo9429
    | Bar

[<RequireQualifiedAccess>]
module Foo9430 =
    let foo: Foo9430 = Foo9430.Foo Foo9429.foo

    let tryGetFoo (foo: Foo9430) : Foo9429 option =
        match foo with
        | Foo9430.Foo foo -> Some foo
        | Foo9430.Bar -> None
