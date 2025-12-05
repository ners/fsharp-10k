namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7432 =
    | Foo of Foo7431
    | Bar

[<RequireQualifiedAccess>]
module Foo7432 =
    let foo: Foo7432 = Foo7432.Foo Foo7431.foo

    let tryGetFoo (foo: Foo7432) : Foo7431 option =
        match foo with
        | Foo7432.Foo foo -> Some foo
        | Foo7432.Bar -> None
