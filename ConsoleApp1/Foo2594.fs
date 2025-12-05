namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2594 =
    | Foo of Foo2593
    | Bar

[<RequireQualifiedAccess>]
module Foo2594 =
    let foo: Foo2594 = Foo2594.Foo Foo2593.foo

    let tryGetFoo (foo: Foo2594) : Foo2593 option =
        match foo with
        | Foo2594.Foo foo -> Some foo
        | Foo2594.Bar -> None
