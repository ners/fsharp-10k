namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9858 =
    | Foo of Foo9857
    | Bar

[<RequireQualifiedAccess>]
module Foo9858 =
    let foo: Foo9858 = Foo9858.Foo Foo9857.foo

    let tryGetFoo (foo: Foo9858) : Foo9857 option =
        match foo with
        | Foo9858.Foo foo -> Some foo
        | Foo9858.Bar -> None
