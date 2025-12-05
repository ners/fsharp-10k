namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5597 =
    | Foo of Foo5596
    | Bar

[<RequireQualifiedAccess>]
module Foo5597 =
    let foo: Foo5597 = Foo5597.Foo Foo5596.foo

    let tryGetFoo (foo: Foo5597) : Foo5596 option =
        match foo with
        | Foo5597.Foo foo -> Some foo
        | Foo5597.Bar -> None
