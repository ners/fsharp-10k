namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7126 =
    | Foo of Foo7125
    | Bar

[<RequireQualifiedAccess>]
module Foo7126 =
    let foo: Foo7126 = Foo7126.Foo Foo7125.foo

    let tryGetFoo (foo: Foo7126) : Foo7125 option =
        match foo with
        | Foo7126.Foo foo -> Some foo
        | Foo7126.Bar -> None
