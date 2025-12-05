namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7510 =
    | Foo of Foo7509
    | Bar

[<RequireQualifiedAccess>]
module Foo7510 =
    let foo: Foo7510 = Foo7510.Foo Foo7509.foo

    let tryGetFoo (foo: Foo7510) : Foo7509 option =
        match foo with
        | Foo7510.Foo foo -> Some foo
        | Foo7510.Bar -> None
