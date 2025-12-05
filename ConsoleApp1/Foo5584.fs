namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5584 =
    | Foo of Foo5583
    | Bar

[<RequireQualifiedAccess>]
module Foo5584 =
    let foo: Foo5584 = Foo5584.Foo Foo5583.foo

    let tryGetFoo (foo: Foo5584) : Foo5583 option =
        match foo with
        | Foo5584.Foo foo -> Some foo
        | Foo5584.Bar -> None
