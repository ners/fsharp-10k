namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5774 =
    | Foo of Foo5773
    | Bar

[<RequireQualifiedAccess>]
module Foo5774 =
    let foo: Foo5774 = Foo5774.Foo Foo5773.foo

    let tryGetFoo (foo: Foo5774) : Foo5773 option =
        match foo with
        | Foo5774.Foo foo -> Some foo
        | Foo5774.Bar -> None
