namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7684 =
    | Foo of Foo7683
    | Bar

[<RequireQualifiedAccess>]
module Foo7684 =
    let foo: Foo7684 = Foo7684.Foo Foo7683.foo

    let tryGetFoo (foo: Foo7684) : Foo7683 option =
        match foo with
        | Foo7684.Foo foo -> Some foo
        | Foo7684.Bar -> None
