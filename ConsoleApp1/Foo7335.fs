namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7335 =
    | Foo of Foo7334
    | Bar

[<RequireQualifiedAccess>]
module Foo7335 =
    let foo: Foo7335 = Foo7335.Foo Foo7334.foo

    let tryGetFoo (foo: Foo7335) : Foo7334 option =
        match foo with
        | Foo7335.Foo foo -> Some foo
        | Foo7335.Bar -> None
