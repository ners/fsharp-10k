namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7304 =
    | Foo of Foo7303
    | Bar

[<RequireQualifiedAccess>]
module Foo7304 =
    let foo: Foo7304 = Foo7304.Foo Foo7303.foo

    let tryGetFoo (foo: Foo7304) : Foo7303 option =
        match foo with
        | Foo7304.Foo foo -> Some foo
        | Foo7304.Bar -> None
