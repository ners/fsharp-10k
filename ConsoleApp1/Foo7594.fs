namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7594 =
    | Foo of Foo7593
    | Bar

[<RequireQualifiedAccess>]
module Foo7594 =
    let foo: Foo7594 = Foo7594.Foo Foo7593.foo

    let tryGetFoo (foo: Foo7594) : Foo7593 option =
        match foo with
        | Foo7594.Foo foo -> Some foo
        | Foo7594.Bar -> None
