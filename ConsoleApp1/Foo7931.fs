namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7931 =
    | Foo of Foo7930
    | Bar

[<RequireQualifiedAccess>]
module Foo7931 =
    let foo: Foo7931 = Foo7931.Foo Foo7930.foo

    let tryGetFoo (foo: Foo7931) : Foo7930 option =
        match foo with
        | Foo7931.Foo foo -> Some foo
        | Foo7931.Bar -> None
