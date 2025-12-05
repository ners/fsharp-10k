namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7109 =
    | Foo of Foo7108
    | Bar

[<RequireQualifiedAccess>]
module Foo7109 =
    let foo: Foo7109 = Foo7109.Foo Foo7108.foo

    let tryGetFoo (foo: Foo7109) : Foo7108 option =
        match foo with
        | Foo7109.Foo foo -> Some foo
        | Foo7109.Bar -> None
