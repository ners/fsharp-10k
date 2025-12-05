namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7643 =
    | Foo of Foo7642
    | Bar

[<RequireQualifiedAccess>]
module Foo7643 =
    let foo: Foo7643 = Foo7643.Foo Foo7642.foo

    let tryGetFoo (foo: Foo7643) : Foo7642 option =
        match foo with
        | Foo7643.Foo foo -> Some foo
        | Foo7643.Bar -> None
