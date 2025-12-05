namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5759 =
    | Foo of Foo5758
    | Bar

[<RequireQualifiedAccess>]
module Foo5759 =
    let foo: Foo5759 = Foo5759.Foo Foo5758.foo

    let tryGetFoo (foo: Foo5759) : Foo5758 option =
        match foo with
        | Foo5759.Foo foo -> Some foo
        | Foo5759.Bar -> None
