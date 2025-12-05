namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7387 =
    | Foo of Foo7386
    | Bar

[<RequireQualifiedAccess>]
module Foo7387 =
    let foo: Foo7387 = Foo7387.Foo Foo7386.foo

    let tryGetFoo (foo: Foo7387) : Foo7386 option =
        match foo with
        | Foo7387.Foo foo -> Some foo
        | Foo7387.Bar -> None
