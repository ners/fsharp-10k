namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5124 =
    | Foo of Foo5123
    | Bar

[<RequireQualifiedAccess>]
module Foo5124 =
    let foo: Foo5124 = Foo5124.Foo Foo5123.foo

    let tryGetFoo (foo: Foo5124) : Foo5123 option =
        match foo with
        | Foo5124.Foo foo -> Some foo
        | Foo5124.Bar -> None
