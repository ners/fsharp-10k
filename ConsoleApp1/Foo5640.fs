namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5640 =
    | Foo of Foo5639
    | Bar

[<RequireQualifiedAccess>]
module Foo5640 =
    let foo: Foo5640 = Foo5640.Foo Foo5639.foo

    let tryGetFoo (foo: Foo5640) : Foo5639 option =
        match foo with
        | Foo5640.Foo foo -> Some foo
        | Foo5640.Bar -> None
