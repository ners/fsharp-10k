namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5540 =
    | Foo of Foo5539
    | Bar

[<RequireQualifiedAccess>]
module Foo5540 =
    let foo: Foo5540 = Foo5540.Foo Foo5539.foo

    let tryGetFoo (foo: Foo5540) : Foo5539 option =
        match foo with
        | Foo5540.Foo foo -> Some foo
        | Foo5540.Bar -> None
