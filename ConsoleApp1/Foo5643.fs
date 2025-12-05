namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5643 =
    | Foo of Foo5642
    | Bar

[<RequireQualifiedAccess>]
module Foo5643 =
    let foo: Foo5643 = Foo5643.Foo Foo5642.foo

    let tryGetFoo (foo: Foo5643) : Foo5642 option =
        match foo with
        | Foo5643.Foo foo -> Some foo
        | Foo5643.Bar -> None
