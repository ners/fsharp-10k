namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5752 =
    | Foo of Foo5751
    | Bar

[<RequireQualifiedAccess>]
module Foo5752 =
    let foo: Foo5752 = Foo5752.Foo Foo5751.foo

    let tryGetFoo (foo: Foo5752) : Foo5751 option =
        match foo with
        | Foo5752.Foo foo -> Some foo
        | Foo5752.Bar -> None
