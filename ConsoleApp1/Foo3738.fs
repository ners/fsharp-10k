namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3738 =
    | Foo of Foo3737
    | Bar

[<RequireQualifiedAccess>]
module Foo3738 =
    let foo: Foo3738 = Foo3738.Foo Foo3737.foo

    let tryGetFoo (foo: Foo3738) : Foo3737 option =
        match foo with
        | Foo3738.Foo foo -> Some foo
        | Foo3738.Bar -> None
