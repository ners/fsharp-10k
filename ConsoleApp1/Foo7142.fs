namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7142 =
    | Foo of Foo7141
    | Bar

[<RequireQualifiedAccess>]
module Foo7142 =
    let foo: Foo7142 = Foo7142.Foo Foo7141.foo

    let tryGetFoo (foo: Foo7142) : Foo7141 option =
        match foo with
        | Foo7142.Foo foo -> Some foo
        | Foo7142.Bar -> None
