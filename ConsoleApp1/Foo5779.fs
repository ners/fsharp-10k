namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5779 =
    | Foo of Foo5778
    | Bar

[<RequireQualifiedAccess>]
module Foo5779 =
    let foo: Foo5779 = Foo5779.Foo Foo5778.foo

    let tryGetFoo (foo: Foo5779) : Foo5778 option =
        match foo with
        | Foo5779.Foo foo -> Some foo
        | Foo5779.Bar -> None
