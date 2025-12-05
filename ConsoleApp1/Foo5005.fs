namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5005 =
    | Foo of Foo5004
    | Bar

[<RequireQualifiedAccess>]
module Foo5005 =
    let foo: Foo5005 = Foo5005.Foo Foo5004.foo

    let tryGetFoo (foo: Foo5005) : Foo5004 option =
        match foo with
        | Foo5005.Foo foo -> Some foo
        | Foo5005.Bar -> None
