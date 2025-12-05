namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7212 =
    | Foo of Foo7211
    | Bar

[<RequireQualifiedAccess>]
module Foo7212 =
    let foo: Foo7212 = Foo7212.Foo Foo7211.foo

    let tryGetFoo (foo: Foo7212) : Foo7211 option =
        match foo with
        | Foo7212.Foo foo -> Some foo
        | Foo7212.Bar -> None
