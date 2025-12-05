namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7540 =
    | Foo of Foo7539
    | Bar

[<RequireQualifiedAccess>]
module Foo7540 =
    let foo: Foo7540 = Foo7540.Foo Foo7539.foo

    let tryGetFoo (foo: Foo7540) : Foo7539 option =
        match foo with
        | Foo7540.Foo foo -> Some foo
        | Foo7540.Bar -> None
