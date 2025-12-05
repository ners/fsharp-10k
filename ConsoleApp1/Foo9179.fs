namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9179 =
    | Foo of Foo9178
    | Bar

[<RequireQualifiedAccess>]
module Foo9179 =
    let foo: Foo9179 = Foo9179.Foo Foo9178.foo

    let tryGetFoo (foo: Foo9179) : Foo9178 option =
        match foo with
        | Foo9179.Foo foo -> Some foo
        | Foo9179.Bar -> None
