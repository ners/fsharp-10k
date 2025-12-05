namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2770 =
    | Foo of Foo2769
    | Bar

[<RequireQualifiedAccess>]
module Foo2770 =
    let foo: Foo2770 = Foo2770.Foo Foo2769.foo

    let tryGetFoo (foo: Foo2770) : Foo2769 option =
        match foo with
        | Foo2770.Foo foo -> Some foo
        | Foo2770.Bar -> None
