namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7143 =
    | Foo of Foo7142
    | Bar

[<RequireQualifiedAccess>]
module Foo7143 =
    let foo: Foo7143 = Foo7143.Foo Foo7142.foo

    let tryGetFoo (foo: Foo7143) : Foo7142 option =
        match foo with
        | Foo7143.Foo foo -> Some foo
        | Foo7143.Bar -> None
