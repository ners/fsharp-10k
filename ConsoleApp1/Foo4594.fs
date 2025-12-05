namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4594 =
    | Foo of Foo4593
    | Bar

[<RequireQualifiedAccess>]
module Foo4594 =
    let foo: Foo4594 = Foo4594.Foo Foo4593.foo

    let tryGetFoo (foo: Foo4594) : Foo4593 option =
        match foo with
        | Foo4594.Foo foo -> Some foo
        | Foo4594.Bar -> None
