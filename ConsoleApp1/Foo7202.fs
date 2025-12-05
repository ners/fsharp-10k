namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7202 =
    | Foo of Foo7201
    | Bar

[<RequireQualifiedAccess>]
module Foo7202 =
    let foo: Foo7202 = Foo7202.Foo Foo7201.foo

    let tryGetFoo (foo: Foo7202) : Foo7201 option =
        match foo with
        | Foo7202.Foo foo -> Some foo
        | Foo7202.Bar -> None
