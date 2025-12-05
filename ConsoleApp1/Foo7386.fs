namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7386 =
    | Foo of Foo7385
    | Bar

[<RequireQualifiedAccess>]
module Foo7386 =
    let foo: Foo7386 = Foo7386.Foo Foo7385.foo

    let tryGetFoo (foo: Foo7386) : Foo7385 option =
        match foo with
        | Foo7386.Foo foo -> Some foo
        | Foo7386.Bar -> None
