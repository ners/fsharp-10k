namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7221 =
    | Foo of Foo7220
    | Bar

[<RequireQualifiedAccess>]
module Foo7221 =
    let foo: Foo7221 = Foo7221.Foo Foo7220.foo

    let tryGetFoo (foo: Foo7221) : Foo7220 option =
        match foo with
        | Foo7221.Foo foo -> Some foo
        | Foo7221.Bar -> None
