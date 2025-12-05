namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7473 =
    | Foo of Foo7472
    | Bar

[<RequireQualifiedAccess>]
module Foo7473 =
    let foo: Foo7473 = Foo7473.Foo Foo7472.foo

    let tryGetFoo (foo: Foo7473) : Foo7472 option =
        match foo with
        | Foo7473.Foo foo -> Some foo
        | Foo7473.Bar -> None
