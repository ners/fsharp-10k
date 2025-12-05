namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7483 =
    | Foo of Foo7482
    | Bar

[<RequireQualifiedAccess>]
module Foo7483 =
    let foo: Foo7483 = Foo7483.Foo Foo7482.foo

    let tryGetFoo (foo: Foo7483) : Foo7482 option =
        match foo with
        | Foo7483.Foo foo -> Some foo
        | Foo7483.Bar -> None
