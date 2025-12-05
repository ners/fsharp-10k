namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7131 =
    | Foo of Foo7130
    | Bar

[<RequireQualifiedAccess>]
module Foo7131 =
    let foo: Foo7131 = Foo7131.Foo Foo7130.foo

    let tryGetFoo (foo: Foo7131) : Foo7130 option =
        match foo with
        | Foo7131.Foo foo -> Some foo
        | Foo7131.Bar -> None
