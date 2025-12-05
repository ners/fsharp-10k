namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7504 =
    | Foo of Foo7503
    | Bar

[<RequireQualifiedAccess>]
module Foo7504 =
    let foo: Foo7504 = Foo7504.Foo Foo7503.foo

    let tryGetFoo (foo: Foo7504) : Foo7503 option =
        match foo with
        | Foo7504.Foo foo -> Some foo
        | Foo7504.Bar -> None
