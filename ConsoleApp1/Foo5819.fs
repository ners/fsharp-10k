namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5819 =
    | Foo of Foo5818
    | Bar

[<RequireQualifiedAccess>]
module Foo5819 =
    let foo: Foo5819 = Foo5819.Foo Foo5818.foo

    let tryGetFoo (foo: Foo5819) : Foo5818 option =
        match foo with
        | Foo5819.Foo foo -> Some foo
        | Foo5819.Bar -> None
