namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9594 =
    | Foo of Foo9593
    | Bar

[<RequireQualifiedAccess>]
module Foo9594 =
    let foo: Foo9594 = Foo9594.Foo Foo9593.foo

    let tryGetFoo (foo: Foo9594) : Foo9593 option =
        match foo with
        | Foo9594.Foo foo -> Some foo
        | Foo9594.Bar -> None
