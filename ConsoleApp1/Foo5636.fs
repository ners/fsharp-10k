namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5636 =
    | Foo of Foo5635
    | Bar

[<RequireQualifiedAccess>]
module Foo5636 =
    let foo: Foo5636 = Foo5636.Foo Foo5635.foo

    let tryGetFoo (foo: Foo5636) : Foo5635 option =
        match foo with
        | Foo5636.Foo foo -> Some foo
        | Foo5636.Bar -> None
