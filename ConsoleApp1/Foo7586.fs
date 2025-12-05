namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7586 =
    | Foo of Foo7585
    | Bar

[<RequireQualifiedAccess>]
module Foo7586 =
    let foo: Foo7586 = Foo7586.Foo Foo7585.foo

    let tryGetFoo (foo: Foo7586) : Foo7585 option =
        match foo with
        | Foo7586.Foo foo -> Some foo
        | Foo7586.Bar -> None
