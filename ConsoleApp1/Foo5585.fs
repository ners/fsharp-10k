namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5585 =
    | Foo of Foo5584
    | Bar

[<RequireQualifiedAccess>]
module Foo5585 =
    let foo: Foo5585 = Foo5585.Foo Foo5584.foo

    let tryGetFoo (foo: Foo5585) : Foo5584 option =
        match foo with
        | Foo5585.Foo foo -> Some foo
        | Foo5585.Bar -> None
