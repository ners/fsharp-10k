namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5764 =
    | Foo of Foo5763
    | Bar

[<RequireQualifiedAccess>]
module Foo5764 =
    let foo: Foo5764 = Foo5764.Foo Foo5763.foo

    let tryGetFoo (foo: Foo5764) : Foo5763 option =
        match foo with
        | Foo5764.Foo foo -> Some foo
        | Foo5764.Bar -> None
