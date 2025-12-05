namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7585 =
    | Foo of Foo7584
    | Bar

[<RequireQualifiedAccess>]
module Foo7585 =
    let foo: Foo7585 = Foo7585.Foo Foo7584.foo

    let tryGetFoo (foo: Foo7585) : Foo7584 option =
        match foo with
        | Foo7585.Foo foo -> Some foo
        | Foo7585.Bar -> None
