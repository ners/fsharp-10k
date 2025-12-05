namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5208 =
    | Foo of Foo5207
    | Bar

[<RequireQualifiedAccess>]
module Foo5208 =
    let foo: Foo5208 = Foo5208.Foo Foo5207.foo

    let tryGetFoo (foo: Foo5208) : Foo5207 option =
        match foo with
        | Foo5208.Foo foo -> Some foo
        | Foo5208.Bar -> None
