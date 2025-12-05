namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5146 =
    | Foo of Foo5145
    | Bar

[<RequireQualifiedAccess>]
module Foo5146 =
    let foo: Foo5146 = Foo5146.Foo Foo5145.foo

    let tryGetFoo (foo: Foo5146) : Foo5145 option =
        match foo with
        | Foo5146.Foo foo -> Some foo
        | Foo5146.Bar -> None
