namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5631 =
    | Foo of Foo5630
    | Bar

[<RequireQualifiedAccess>]
module Foo5631 =
    let foo: Foo5631 = Foo5631.Foo Foo5630.foo

    let tryGetFoo (foo: Foo5631) : Foo5630 option =
        match foo with
        | Foo5631.Foo foo -> Some foo
        | Foo5631.Bar -> None
