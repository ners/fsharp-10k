namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7560 =
    | Foo of Foo7559
    | Bar

[<RequireQualifiedAccess>]
module Foo7560 =
    let foo: Foo7560 = Foo7560.Foo Foo7559.foo

    let tryGetFoo (foo: Foo7560) : Foo7559 option =
        match foo with
        | Foo7560.Foo foo -> Some foo
        | Foo7560.Bar -> None
