namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7531 =
    | Foo of Foo7530
    | Bar

[<RequireQualifiedAccess>]
module Foo7531 =
    let foo: Foo7531 = Foo7531.Foo Foo7530.foo

    let tryGetFoo (foo: Foo7531) : Foo7530 option =
        match foo with
        | Foo7531.Foo foo -> Some foo
        | Foo7531.Bar -> None
