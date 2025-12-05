namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7784 =
    | Foo of Foo7783
    | Bar

[<RequireQualifiedAccess>]
module Foo7784 =
    let foo: Foo7784 = Foo7784.Foo Foo7783.foo

    let tryGetFoo (foo: Foo7784) : Foo7783 option =
        match foo with
        | Foo7784.Foo foo -> Some foo
        | Foo7784.Bar -> None
