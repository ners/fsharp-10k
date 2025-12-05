namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7456 =
    | Foo of Foo7455
    | Bar

[<RequireQualifiedAccess>]
module Foo7456 =
    let foo: Foo7456 = Foo7456.Foo Foo7455.foo

    let tryGetFoo (foo: Foo7456) : Foo7455 option =
        match foo with
        | Foo7456.Foo foo -> Some foo
        | Foo7456.Bar -> None
