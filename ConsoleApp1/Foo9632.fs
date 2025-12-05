namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9632 =
    | Foo of Foo9631
    | Bar

[<RequireQualifiedAccess>]
module Foo9632 =
    let foo: Foo9632 = Foo9632.Foo Foo9631.foo

    let tryGetFoo (foo: Foo9632) : Foo9631 option =
        match foo with
        | Foo9632.Foo foo -> Some foo
        | Foo9632.Bar -> None
