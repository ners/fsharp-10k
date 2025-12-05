namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7130 =
    | Foo of Foo7129
    | Bar

[<RequireQualifiedAccess>]
module Foo7130 =
    let foo: Foo7130 = Foo7130.Foo Foo7129.foo

    let tryGetFoo (foo: Foo7130) : Foo7129 option =
        match foo with
        | Foo7130.Foo foo -> Some foo
        | Foo7130.Bar -> None
