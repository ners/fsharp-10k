namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7468 =
    | Foo of Foo7467
    | Bar

[<RequireQualifiedAccess>]
module Foo7468 =
    let foo: Foo7468 = Foo7468.Foo Foo7467.foo

    let tryGetFoo (foo: Foo7468) : Foo7467 option =
        match foo with
        | Foo7468.Foo foo -> Some foo
        | Foo7468.Bar -> None
