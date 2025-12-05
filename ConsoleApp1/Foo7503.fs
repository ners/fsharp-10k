namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7503 =
    | Foo of Foo7502
    | Bar

[<RequireQualifiedAccess>]
module Foo7503 =
    let foo: Foo7503 = Foo7503.Foo Foo7502.foo

    let tryGetFoo (foo: Foo7503) : Foo7502 option =
        match foo with
        | Foo7503.Foo foo -> Some foo
        | Foo7503.Bar -> None
