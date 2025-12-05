namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7812 =
    | Foo of Foo7811
    | Bar

[<RequireQualifiedAccess>]
module Foo7812 =
    let foo: Foo7812 = Foo7812.Foo Foo7811.foo

    let tryGetFoo (foo: Foo7812) : Foo7811 option =
        match foo with
        | Foo7812.Foo foo -> Some foo
        | Foo7812.Bar -> None
