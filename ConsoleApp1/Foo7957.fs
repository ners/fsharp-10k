namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7957 =
    | Foo of Foo7956
    | Bar

[<RequireQualifiedAccess>]
module Foo7957 =
    let foo: Foo7957 = Foo7957.Foo Foo7956.foo

    let tryGetFoo (foo: Foo7957) : Foo7956 option =
        match foo with
        | Foo7957.Foo foo -> Some foo
        | Foo7957.Bar -> None
