namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7689 =
    | Foo of Foo7688
    | Bar

[<RequireQualifiedAccess>]
module Foo7689 =
    let foo: Foo7689 = Foo7689.Foo Foo7688.foo

    let tryGetFoo (foo: Foo7689) : Foo7688 option =
        match foo with
        | Foo7689.Foo foo -> Some foo
        | Foo7689.Bar -> None
