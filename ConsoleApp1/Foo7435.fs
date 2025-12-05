namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7435 =
    | Foo of Foo7434
    | Bar

[<RequireQualifiedAccess>]
module Foo7435 =
    let foo: Foo7435 = Foo7435.Foo Foo7434.foo

    let tryGetFoo (foo: Foo7435) : Foo7434 option =
        match foo with
        | Foo7435.Foo foo -> Some foo
        | Foo7435.Bar -> None
