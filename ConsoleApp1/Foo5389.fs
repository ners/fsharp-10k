namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5389 =
    | Foo of Foo5388
    | Bar

[<RequireQualifiedAccess>]
module Foo5389 =
    let foo: Foo5389 = Foo5389.Foo Foo5388.foo

    let tryGetFoo (foo: Foo5389) : Foo5388 option =
        match foo with
        | Foo5389.Foo foo -> Some foo
        | Foo5389.Bar -> None
