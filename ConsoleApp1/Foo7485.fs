namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7485 =
    | Foo of Foo7484
    | Bar

[<RequireQualifiedAccess>]
module Foo7485 =
    let foo: Foo7485 = Foo7485.Foo Foo7484.foo

    let tryGetFoo (foo: Foo7485) : Foo7484 option =
        match foo with
        | Foo7485.Foo foo -> Some foo
        | Foo7485.Bar -> None
