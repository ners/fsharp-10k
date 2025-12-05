namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7373 =
    | Foo of Foo7372
    | Bar

[<RequireQualifiedAccess>]
module Foo7373 =
    let foo: Foo7373 = Foo7373.Foo Foo7372.foo

    let tryGetFoo (foo: Foo7373) : Foo7372 option =
        match foo with
        | Foo7373.Foo foo -> Some foo
        | Foo7373.Bar -> None
