namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7565 =
    | Foo of Foo7564
    | Bar

[<RequireQualifiedAccess>]
module Foo7565 =
    let foo: Foo7565 = Foo7565.Foo Foo7564.foo

    let tryGetFoo (foo: Foo7565) : Foo7564 option =
        match foo with
        | Foo7565.Foo foo -> Some foo
        | Foo7565.Bar -> None
