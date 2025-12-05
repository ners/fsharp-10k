namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7706 =
    | Foo of Foo7705
    | Bar

[<RequireQualifiedAccess>]
module Foo7706 =
    let foo: Foo7706 = Foo7706.Foo Foo7705.foo

    let tryGetFoo (foo: Foo7706) : Foo7705 option =
        match foo with
        | Foo7706.Foo foo -> Some foo
        | Foo7706.Bar -> None
