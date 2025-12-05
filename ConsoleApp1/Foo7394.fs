namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7394 =
    | Foo of Foo7393
    | Bar

[<RequireQualifiedAccess>]
module Foo7394 =
    let foo: Foo7394 = Foo7394.Foo Foo7393.foo

    let tryGetFoo (foo: Foo7394) : Foo7393 option =
        match foo with
        | Foo7394.Foo foo -> Some foo
        | Foo7394.Bar -> None
