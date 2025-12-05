namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9786 =
    | Foo of Foo9785
    | Bar

[<RequireQualifiedAccess>]
module Foo9786 =
    let foo: Foo9786 = Foo9786.Foo Foo9785.foo

    let tryGetFoo (foo: Foo9786) : Foo9785 option =
        match foo with
        | Foo9786.Foo foo -> Some foo
        | Foo9786.Bar -> None
