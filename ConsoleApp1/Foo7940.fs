namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7940 =
    | Foo of Foo7939
    | Bar

[<RequireQualifiedAccess>]
module Foo7940 =
    let foo: Foo7940 = Foo7940.Foo Foo7939.foo

    let tryGetFoo (foo: Foo7940) : Foo7939 option =
        match foo with
        | Foo7940.Foo foo -> Some foo
        | Foo7940.Bar -> None
