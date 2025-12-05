namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5646 =
    | Foo of Foo5645
    | Bar

[<RequireQualifiedAccess>]
module Foo5646 =
    let foo: Foo5646 = Foo5646.Foo Foo5645.foo

    let tryGetFoo (foo: Foo5646) : Foo5645 option =
        match foo with
        | Foo5646.Foo foo -> Some foo
        | Foo5646.Bar -> None
