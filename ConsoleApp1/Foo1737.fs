namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1737 =
    | Foo of Foo1736
    | Bar

[<RequireQualifiedAccess>]
module Foo1737 =
    let foo: Foo1737 = Foo1737.Foo Foo1736.foo

    let tryGetFoo (foo: Foo1737) : Foo1736 option =
        match foo with
        | Foo1737.Foo foo -> Some foo
        | Foo1737.Bar -> None
