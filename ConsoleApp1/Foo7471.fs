namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7471 =
    | Foo of Foo7470
    | Bar

[<RequireQualifiedAccess>]
module Foo7471 =
    let foo: Foo7471 = Foo7471.Foo Foo7470.foo

    let tryGetFoo (foo: Foo7471) : Foo7470 option =
        match foo with
        | Foo7471.Foo foo -> Some foo
        | Foo7471.Bar -> None
