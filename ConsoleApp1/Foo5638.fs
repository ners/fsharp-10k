namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5638 =
    | Foo of Foo5637
    | Bar

[<RequireQualifiedAccess>]
module Foo5638 =
    let foo: Foo5638 = Foo5638.Foo Foo5637.foo

    let tryGetFoo (foo: Foo5638) : Foo5637 option =
        match foo with
        | Foo5638.Foo foo -> Some foo
        | Foo5638.Bar -> None
