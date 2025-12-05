namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5519 =
    | Foo of Foo5518
    | Bar

[<RequireQualifiedAccess>]
module Foo5519 =
    let foo: Foo5519 = Foo5519.Foo Foo5518.foo

    let tryGetFoo (foo: Foo5519) : Foo5518 option =
        match foo with
        | Foo5519.Foo foo -> Some foo
        | Foo5519.Bar -> None
