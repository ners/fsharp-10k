namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5474 =
    | Foo of Foo5473
    | Bar

[<RequireQualifiedAccess>]
module Foo5474 =
    let foo: Foo5474 = Foo5474.Foo Foo5473.foo

    let tryGetFoo (foo: Foo5474) : Foo5473 option =
        match foo with
        | Foo5474.Foo foo -> Some foo
        | Foo5474.Bar -> None
