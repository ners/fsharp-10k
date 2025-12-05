namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5639 =
    | Foo of Foo5638
    | Bar

[<RequireQualifiedAccess>]
module Foo5639 =
    let foo: Foo5639 = Foo5639.Foo Foo5638.foo

    let tryGetFoo (foo: Foo5639) : Foo5638 option =
        match foo with
        | Foo5639.Foo foo -> Some foo
        | Foo5639.Bar -> None
