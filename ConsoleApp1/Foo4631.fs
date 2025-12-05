namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4631 =
    | Foo of Foo4630
    | Bar

[<RequireQualifiedAccess>]
module Foo4631 =
    let foo: Foo4631 = Foo4631.Foo Foo4630.foo

    let tryGetFoo (foo: Foo4631) : Foo4630 option =
        match foo with
        | Foo4631.Foo foo -> Some foo
        | Foo4631.Bar -> None
