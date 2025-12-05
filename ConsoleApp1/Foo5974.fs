namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5974 =
    | Foo of Foo5973
    | Bar

[<RequireQualifiedAccess>]
module Foo5974 =
    let foo: Foo5974 = Foo5974.Foo Foo5973.foo

    let tryGetFoo (foo: Foo5974) : Foo5973 option =
        match foo with
        | Foo5974.Foo foo -> Some foo
        | Foo5974.Bar -> None
