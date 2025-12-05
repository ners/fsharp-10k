namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7052 =
    | Foo of Foo7051
    | Bar

[<RequireQualifiedAccess>]
module Foo7052 =
    let foo: Foo7052 = Foo7052.Foo Foo7051.foo

    let tryGetFoo (foo: Foo7052) : Foo7051 option =
        match foo with
        | Foo7052.Foo foo -> Some foo
        | Foo7052.Bar -> None
