namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5789 =
    | Foo of Foo5788
    | Bar

[<RequireQualifiedAccess>]
module Foo5789 =
    let foo: Foo5789 = Foo5789.Foo Foo5788.foo

    let tryGetFoo (foo: Foo5789) : Foo5788 option =
        match foo with
        | Foo5789.Foo foo -> Some foo
        | Foo5789.Bar -> None
