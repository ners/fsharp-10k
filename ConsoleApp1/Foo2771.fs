namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2771 =
    | Foo of Foo2770
    | Bar

[<RequireQualifiedAccess>]
module Foo2771 =
    let foo: Foo2771 = Foo2771.Foo Foo2770.foo

    let tryGetFoo (foo: Foo2771) : Foo2770 option =
        match foo with
        | Foo2771.Foo foo -> Some foo
        | Foo2771.Bar -> None
