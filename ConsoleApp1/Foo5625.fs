namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5625 =
    | Foo of Foo5624
    | Bar

[<RequireQualifiedAccess>]
module Foo5625 =
    let foo: Foo5625 = Foo5625.Foo Foo5624.foo

    let tryGetFoo (foo: Foo5625) : Foo5624 option =
        match foo with
        | Foo5625.Foo foo -> Some foo
        | Foo5625.Bar -> None
