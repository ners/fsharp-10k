namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7770 =
    | Foo of Foo7769
    | Bar

[<RequireQualifiedAccess>]
module Foo7770 =
    let foo: Foo7770 = Foo7770.Foo Foo7769.foo

    let tryGetFoo (foo: Foo7770) : Foo7769 option =
        match foo with
        | Foo7770.Foo foo -> Some foo
        | Foo7770.Bar -> None
