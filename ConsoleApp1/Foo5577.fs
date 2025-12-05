namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5577 =
    | Foo of Foo5576
    | Bar

[<RequireQualifiedAccess>]
module Foo5577 =
    let foo: Foo5577 = Foo5577.Foo Foo5576.foo

    let tryGetFoo (foo: Foo5577) : Foo5576 option =
        match foo with
        | Foo5577.Foo foo -> Some foo
        | Foo5577.Bar -> None
