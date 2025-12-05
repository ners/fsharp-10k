namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5529 =
    | Foo of Foo5528
    | Bar

[<RequireQualifiedAccess>]
module Foo5529 =
    let foo: Foo5529 = Foo5529.Foo Foo5528.foo

    let tryGetFoo (foo: Foo5529) : Foo5528 option =
        match foo with
        | Foo5529.Foo foo -> Some foo
        | Foo5529.Bar -> None
