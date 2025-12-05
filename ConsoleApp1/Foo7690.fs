namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7690 =
    | Foo of Foo7689
    | Bar

[<RequireQualifiedAccess>]
module Foo7690 =
    let foo: Foo7690 = Foo7690.Foo Foo7689.foo

    let tryGetFoo (foo: Foo7690) : Foo7689 option =
        match foo with
        | Foo7690.Foo foo -> Some foo
        | Foo7690.Bar -> None
