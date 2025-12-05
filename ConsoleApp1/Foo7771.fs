namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7771 =
    | Foo of Foo7770
    | Bar

[<RequireQualifiedAccess>]
module Foo7771 =
    let foo: Foo7771 = Foo7771.Foo Foo7770.foo

    let tryGetFoo (foo: Foo7771) : Foo7770 option =
        match foo with
        | Foo7771.Foo foo -> Some foo
        | Foo7771.Bar -> None
