namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5470 =
    | Foo of Foo5469
    | Bar

[<RequireQualifiedAccess>]
module Foo5470 =
    let foo: Foo5470 = Foo5470.Foo Foo5469.foo

    let tryGetFoo (foo: Foo5470) : Foo5469 option =
        match foo with
        | Foo5470.Foo foo -> Some foo
        | Foo5470.Bar -> None
