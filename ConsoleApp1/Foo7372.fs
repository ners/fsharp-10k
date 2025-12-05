namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7372 =
    | Foo of Foo7371
    | Bar

[<RequireQualifiedAccess>]
module Foo7372 =
    let foo: Foo7372 = Foo7372.Foo Foo7371.foo

    let tryGetFoo (foo: Foo7372) : Foo7371 option =
        match foo with
        | Foo7372.Foo foo -> Some foo
        | Foo7372.Bar -> None
