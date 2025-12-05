namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5797 =
    | Foo of Foo5796
    | Bar

[<RequireQualifiedAccess>]
module Foo5797 =
    let foo: Foo5797 = Foo5797.Foo Foo5796.foo

    let tryGetFoo (foo: Foo5797) : Foo5796 option =
        match foo with
        | Foo5797.Foo foo -> Some foo
        | Foo5797.Bar -> None
