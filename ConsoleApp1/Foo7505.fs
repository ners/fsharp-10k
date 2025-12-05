namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7505 =
    | Foo of Foo7504
    | Bar

[<RequireQualifiedAccess>]
module Foo7505 =
    let foo: Foo7505 = Foo7505.Foo Foo7504.foo

    let tryGetFoo (foo: Foo7505) : Foo7504 option =
        match foo with
        | Foo7505.Foo foo -> Some foo
        | Foo7505.Bar -> None
