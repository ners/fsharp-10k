namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7416 =
    | Foo of Foo7415
    | Bar

[<RequireQualifiedAccess>]
module Foo7416 =
    let foo: Foo7416 = Foo7416.Foo Foo7415.foo

    let tryGetFoo (foo: Foo7416) : Foo7415 option =
        match foo with
        | Foo7416.Foo foo -> Some foo
        | Foo7416.Bar -> None
