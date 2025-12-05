namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7813 =
    | Foo of Foo7812
    | Bar

[<RequireQualifiedAccess>]
module Foo7813 =
    let foo: Foo7813 = Foo7813.Foo Foo7812.foo

    let tryGetFoo (foo: Foo7813) : Foo7812 option =
        match foo with
        | Foo7813.Foo foo -> Some foo
        | Foo7813.Bar -> None
