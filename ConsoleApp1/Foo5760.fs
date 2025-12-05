namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5760 =
    | Foo of Foo5759
    | Bar

[<RequireQualifiedAccess>]
module Foo5760 =
    let foo: Foo5760 = Foo5760.Foo Foo5759.foo

    let tryGetFoo (foo: Foo5760) : Foo5759 option =
        match foo with
        | Foo5760.Foo foo -> Some foo
        | Foo5760.Bar -> None
