namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4350 =
    | Foo of Foo4349
    | Bar

[<RequireQualifiedAccess>]
module Foo4350 =
    let foo: Foo4350 = Foo4350.Foo Foo4349.foo

    let tryGetFoo (foo: Foo4350) : Foo4349 option =
        match foo with
        | Foo4350.Foo foo -> Some foo
        | Foo4350.Bar -> None
