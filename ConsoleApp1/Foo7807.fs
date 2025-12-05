namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7807 =
    | Foo of Foo7806
    | Bar

[<RequireQualifiedAccess>]
module Foo7807 =
    let foo: Foo7807 = Foo7807.Foo Foo7806.foo

    let tryGetFoo (foo: Foo7807) : Foo7806 option =
        match foo with
        | Foo7807.Foo foo -> Some foo
        | Foo7807.Bar -> None
