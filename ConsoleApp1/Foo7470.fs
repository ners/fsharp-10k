namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7470 =
    | Foo of Foo7469
    | Bar

[<RequireQualifiedAccess>]
module Foo7470 =
    let foo: Foo7470 = Foo7470.Foo Foo7469.foo

    let tryGetFoo (foo: Foo7470) : Foo7469 option =
        match foo with
        | Foo7470.Foo foo -> Some foo
        | Foo7470.Bar -> None
