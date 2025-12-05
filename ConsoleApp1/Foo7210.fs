namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7210 =
    | Foo of Foo7209
    | Bar

[<RequireQualifiedAccess>]
module Foo7210 =
    let foo: Foo7210 = Foo7210.Foo Foo7209.foo

    let tryGetFoo (foo: Foo7210) : Foo7209 option =
        match foo with
        | Foo7210.Foo foo -> Some foo
        | Foo7210.Bar -> None
