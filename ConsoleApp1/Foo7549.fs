namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7549 =
    | Foo of Foo7548
    | Bar

[<RequireQualifiedAccess>]
module Foo7549 =
    let foo: Foo7549 = Foo7549.Foo Foo7548.foo

    let tryGetFoo (foo: Foo7549) : Foo7548 option =
        match foo with
        | Foo7549.Foo foo -> Some foo
        | Foo7549.Bar -> None
