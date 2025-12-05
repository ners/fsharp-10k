namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7837 =
    | Foo of Foo7836
    | Bar

[<RequireQualifiedAccess>]
module Foo7837 =
    let foo: Foo7837 = Foo7837.Foo Foo7836.foo

    let tryGetFoo (foo: Foo7837) : Foo7836 option =
        match foo with
        | Foo7837.Foo foo -> Some foo
        | Foo7837.Bar -> None
