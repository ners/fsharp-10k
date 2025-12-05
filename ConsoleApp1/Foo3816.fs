namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3816 =
    | Foo of Foo3815
    | Bar

[<RequireQualifiedAccess>]
module Foo3816 =
    let foo: Foo3816 = Foo3816.Foo Foo3815.foo

    let tryGetFoo (foo: Foo3816) : Foo3815 option =
        match foo with
        | Foo3816.Foo foo -> Some foo
        | Foo3816.Bar -> None
