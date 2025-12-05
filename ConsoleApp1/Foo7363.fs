namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7363 =
    | Foo of Foo7362
    | Bar

[<RequireQualifiedAccess>]
module Foo7363 =
    let foo: Foo7363 = Foo7363.Foo Foo7362.foo

    let tryGetFoo (foo: Foo7363) : Foo7362 option =
        match foo with
        | Foo7363.Foo foo -> Some foo
        | Foo7363.Bar -> None
