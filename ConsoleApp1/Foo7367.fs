namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7367 =
    | Foo of Foo7366
    | Bar

[<RequireQualifiedAccess>]
module Foo7367 =
    let foo: Foo7367 = Foo7367.Foo Foo7366.foo

    let tryGetFoo (foo: Foo7367) : Foo7366 option =
        match foo with
        | Foo7367.Foo foo -> Some foo
        | Foo7367.Bar -> None
