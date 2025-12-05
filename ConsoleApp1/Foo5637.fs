namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5637 =
    | Foo of Foo5636
    | Bar

[<RequireQualifiedAccess>]
module Foo5637 =
    let foo: Foo5637 = Foo5637.Foo Foo5636.foo

    let tryGetFoo (foo: Foo5637) : Foo5636 option =
        match foo with
        | Foo5637.Foo foo -> Some foo
        | Foo5637.Bar -> None
