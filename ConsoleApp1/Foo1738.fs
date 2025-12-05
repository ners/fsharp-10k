namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1738 =
    | Foo of Foo1737
    | Bar

[<RequireQualifiedAccess>]
module Foo1738 =
    let foo: Foo1738 = Foo1738.Foo Foo1737.foo

    let tryGetFoo (foo: Foo1738) : Foo1737 option =
        match foo with
        | Foo1738.Foo foo -> Some foo
        | Foo1738.Bar -> None
