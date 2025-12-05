namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5558 =
    | Foo of Foo5557
    | Bar

[<RequireQualifiedAccess>]
module Foo5558 =
    let foo: Foo5558 = Foo5558.Foo Foo5557.foo

    let tryGetFoo (foo: Foo5558) : Foo5557 option =
        match foo with
        | Foo5558.Foo foo -> Some foo
        | Foo5558.Bar -> None
