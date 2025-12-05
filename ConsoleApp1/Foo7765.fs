namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7765 =
    | Foo of Foo7764
    | Bar

[<RequireQualifiedAccess>]
module Foo7765 =
    let foo: Foo7765 = Foo7765.Foo Foo7764.foo

    let tryGetFoo (foo: Foo7765) : Foo7764 option =
        match foo with
        | Foo7765.Foo foo -> Some foo
        | Foo7765.Bar -> None
