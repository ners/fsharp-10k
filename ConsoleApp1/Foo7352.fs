namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7352 =
    | Foo of Foo7351
    | Bar

[<RequireQualifiedAccess>]
module Foo7352 =
    let foo: Foo7352 = Foo7352.Foo Foo7351.foo

    let tryGetFoo (foo: Foo7352) : Foo7351 option =
        match foo with
        | Foo7352.Foo foo -> Some foo
        | Foo7352.Bar -> None
