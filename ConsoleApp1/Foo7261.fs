namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7261 =
    | Foo of Foo7260
    | Bar

[<RequireQualifiedAccess>]
module Foo7261 =
    let foo: Foo7261 = Foo7261.Foo Foo7260.foo

    let tryGetFoo (foo: Foo7261) : Foo7260 option =
        match foo with
        | Foo7261.Foo foo -> Some foo
        | Foo7261.Bar -> None
