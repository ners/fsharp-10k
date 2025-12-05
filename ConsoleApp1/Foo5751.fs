namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5751 =
    | Foo of Foo5750
    | Bar

[<RequireQualifiedAccess>]
module Foo5751 =
    let foo: Foo5751 = Foo5751.Foo Foo5750.foo

    let tryGetFoo (foo: Foo5751) : Foo5750 option =
        match foo with
        | Foo5751.Foo foo -> Some foo
        | Foo5751.Bar -> None
