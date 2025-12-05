namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7839 =
    | Foo of Foo7838
    | Bar

[<RequireQualifiedAccess>]
module Foo7839 =
    let foo: Foo7839 = Foo7839.Foo Foo7838.foo

    let tryGetFoo (foo: Foo7839) : Foo7838 option =
        match foo with
        | Foo7839.Foo foo -> Some foo
        | Foo7839.Bar -> None
