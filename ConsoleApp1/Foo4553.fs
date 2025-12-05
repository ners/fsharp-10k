namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4553 =
    | Foo of Foo4552
    | Bar

[<RequireQualifiedAccess>]
module Foo4553 =
    let foo: Foo4553 = Foo4553.Foo Foo4552.foo

    let tryGetFoo (foo: Foo4553) : Foo4552 option =
        match foo with
        | Foo4553.Foo foo -> Some foo
        | Foo4553.Bar -> None
