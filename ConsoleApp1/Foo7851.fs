namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7851 =
    | Foo of Foo7850
    | Bar

[<RequireQualifiedAccess>]
module Foo7851 =
    let foo: Foo7851 = Foo7851.Foo Foo7850.foo

    let tryGetFoo (foo: Foo7851) : Foo7850 option =
        match foo with
        | Foo7851.Foo foo -> Some foo
        | Foo7851.Bar -> None
