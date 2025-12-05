namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5550 =
    | Foo of Foo5549
    | Bar

[<RequireQualifiedAccess>]
module Foo5550 =
    let foo: Foo5550 = Foo5550.Foo Foo5549.foo

    let tryGetFoo (foo: Foo5550) : Foo5549 option =
        match foo with
        | Foo5550.Foo foo -> Some foo
        | Foo5550.Bar -> None
