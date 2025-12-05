namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5598 =
    | Foo of Foo5597
    | Bar

[<RequireQualifiedAccess>]
module Foo5598 =
    let foo: Foo5598 = Foo5598.Foo Foo5597.foo

    let tryGetFoo (foo: Foo5598) : Foo5597 option =
        match foo with
        | Foo5598.Foo foo -> Some foo
        | Foo5598.Bar -> None
