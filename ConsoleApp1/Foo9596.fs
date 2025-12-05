namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9596 =
    | Foo of Foo9595
    | Bar

[<RequireQualifiedAccess>]
module Foo9596 =
    let foo: Foo9596 = Foo9596.Foo Foo9595.foo

    let tryGetFoo (foo: Foo9596) : Foo9595 option =
        match foo with
        | Foo9596.Foo foo -> Some foo
        | Foo9596.Bar -> None
