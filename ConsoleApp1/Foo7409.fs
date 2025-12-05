namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7409 =
    | Foo of Foo7408
    | Bar

[<RequireQualifiedAccess>]
module Foo7409 =
    let foo: Foo7409 = Foo7409.Foo Foo7408.foo

    let tryGetFoo (foo: Foo7409) : Foo7408 option =
        match foo with
        | Foo7409.Foo foo -> Some foo
        | Foo7409.Bar -> None
