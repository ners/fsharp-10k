namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5528 =
    | Foo of Foo5527
    | Bar

[<RequireQualifiedAccess>]
module Foo5528 =
    let foo: Foo5528 = Foo5528.Foo Foo5527.foo

    let tryGetFoo (foo: Foo5528) : Foo5527 option =
        match foo with
        | Foo5528.Foo foo -> Some foo
        | Foo5528.Bar -> None
