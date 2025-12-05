namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7313 =
    | Foo of Foo7312
    | Bar

[<RequireQualifiedAccess>]
module Foo7313 =
    let foo: Foo7313 = Foo7313.Foo Foo7312.foo

    let tryGetFoo (foo: Foo7313) : Foo7312 option =
        match foo with
        | Foo7313.Foo foo -> Some foo
        | Foo7313.Bar -> None
