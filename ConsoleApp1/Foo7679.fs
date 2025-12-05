namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7679 =
    | Foo of Foo7678
    | Bar

[<RequireQualifiedAccess>]
module Foo7679 =
    let foo: Foo7679 = Foo7679.Foo Foo7678.foo

    let tryGetFoo (foo: Foo7679) : Foo7678 option =
        match foo with
        | Foo7679.Foo foo -> Some foo
        | Foo7679.Bar -> None
