namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8594 =
    | Foo of Foo8593
    | Bar

[<RequireQualifiedAccess>]
module Foo8594 =
    let foo: Foo8594 = Foo8594.Foo Foo8593.foo

    let tryGetFoo (foo: Foo8594) : Foo8593 option =
        match foo with
        | Foo8594.Foo foo -> Some foo
        | Foo8594.Bar -> None
