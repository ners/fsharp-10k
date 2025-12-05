namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7274 =
    | Foo of Foo7273
    | Bar

[<RequireQualifiedAccess>]
module Foo7274 =
    let foo: Foo7274 = Foo7274.Foo Foo7273.foo

    let tryGetFoo (foo: Foo7274) : Foo7273 option =
        match foo with
        | Foo7274.Foo foo -> Some foo
        | Foo7274.Bar -> None
