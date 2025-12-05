namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7516 =
    | Foo of Foo7515
    | Bar

[<RequireQualifiedAccess>]
module Foo7516 =
    let foo: Foo7516 = Foo7516.Foo Foo7515.foo

    let tryGetFoo (foo: Foo7516) : Foo7515 option =
        match foo with
        | Foo7516.Foo foo -> Some foo
        | Foo7516.Bar -> None
