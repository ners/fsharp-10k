namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4658 =
    | Foo of Foo4657
    | Bar

[<RequireQualifiedAccess>]
module Foo4658 =
    let foo: Foo4658 = Foo4658.Foo Foo4657.foo

    let tryGetFoo (foo: Foo4658) : Foo4657 option =
        match foo with
        | Foo4658.Foo foo -> Some foo
        | Foo4658.Bar -> None
