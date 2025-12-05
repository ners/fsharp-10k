namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5561 =
    | Foo of Foo5560
    | Bar

[<RequireQualifiedAccess>]
module Foo5561 =
    let foo: Foo5561 = Foo5561.Foo Foo5560.foo

    let tryGetFoo (foo: Foo5561) : Foo5560 option =
        match foo with
        | Foo5561.Foo foo -> Some foo
        | Foo5561.Bar -> None
