namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7498 =
    | Foo of Foo7497
    | Bar

[<RequireQualifiedAccess>]
module Foo7498 =
    let foo: Foo7498 = Foo7498.Foo Foo7497.foo

    let tryGetFoo (foo: Foo7498) : Foo7497 option =
        match foo with
        | Foo7498.Foo foo -> Some foo
        | Foo7498.Bar -> None
