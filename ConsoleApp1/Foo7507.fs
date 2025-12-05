namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7507 =
    | Foo of Foo7506
    | Bar

[<RequireQualifiedAccess>]
module Foo7507 =
    let foo: Foo7507 = Foo7507.Foo Foo7506.foo

    let tryGetFoo (foo: Foo7507) : Foo7506 option =
        match foo with
        | Foo7507.Foo foo -> Some foo
        | Foo7507.Bar -> None
