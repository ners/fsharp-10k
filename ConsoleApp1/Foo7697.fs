namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7697 =
    | Foo of Foo7696
    | Bar

[<RequireQualifiedAccess>]
module Foo7697 =
    let foo: Foo7697 = Foo7697.Foo Foo7696.foo

    let tryGetFoo (foo: Foo7697) : Foo7696 option =
        match foo with
        | Foo7697.Foo foo -> Some foo
        | Foo7697.Bar -> None
