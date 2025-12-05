namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9180 =
    | Foo of Foo9179
    | Bar

[<RequireQualifiedAccess>]
module Foo9180 =
    let foo: Foo9180 = Foo9180.Foo Foo9179.foo

    let tryGetFoo (foo: Foo9180) : Foo9179 option =
        match foo with
        | Foo9180.Foo foo -> Some foo
        | Foo9180.Bar -> None
