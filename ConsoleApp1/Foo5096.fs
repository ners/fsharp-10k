namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5096 =
    | Foo of Foo5095
    | Bar

[<RequireQualifiedAccess>]
module Foo5096 =
    let foo: Foo5096 = Foo5096.Foo Foo5095.foo

    let tryGetFoo (foo: Foo5096) : Foo5095 option =
        match foo with
        | Foo5096.Foo foo -> Some foo
        | Foo5096.Bar -> None
