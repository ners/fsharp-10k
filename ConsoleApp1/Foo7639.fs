namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7639 =
    | Foo of Foo7638
    | Bar

[<RequireQualifiedAccess>]
module Foo7639 =
    let foo: Foo7639 = Foo7639.Foo Foo7638.foo

    let tryGetFoo (foo: Foo7639) : Foo7638 option =
        match foo with
        | Foo7639.Foo foo -> Some foo
        | Foo7639.Bar -> None
