namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7486 =
    | Foo of Foo7485
    | Bar

[<RequireQualifiedAccess>]
module Foo7486 =
    let foo: Foo7486 = Foo7486.Foo Foo7485.foo

    let tryGetFoo (foo: Foo7486) : Foo7485 option =
        match foo with
        | Foo7486.Foo foo -> Some foo
        | Foo7486.Bar -> None
