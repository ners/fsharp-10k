namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7348 =
    | Foo of Foo7347
    | Bar

[<RequireQualifiedAccess>]
module Foo7348 =
    let foo: Foo7348 = Foo7348.Foo Foo7347.foo

    let tryGetFoo (foo: Foo7348) : Foo7347 option =
        match foo with
        | Foo7348.Foo foo -> Some foo
        | Foo7348.Bar -> None
