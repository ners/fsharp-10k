namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7441 =
    | Foo of Foo7440
    | Bar

[<RequireQualifiedAccess>]
module Foo7441 =
    let foo: Foo7441 = Foo7441.Foo Foo7440.foo

    let tryGetFoo (foo: Foo7441) : Foo7440 option =
        match foo with
        | Foo7441.Foo foo -> Some foo
        | Foo7441.Bar -> None
