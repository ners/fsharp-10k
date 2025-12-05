namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5781 =
    | Foo of Foo5780
    | Bar

[<RequireQualifiedAccess>]
module Foo5781 =
    let foo: Foo5781 = Foo5781.Foo Foo5780.foo

    let tryGetFoo (foo: Foo5781) : Foo5780 option =
        match foo with
        | Foo5781.Foo foo -> Some foo
        | Foo5781.Bar -> None
