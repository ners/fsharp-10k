namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7168 =
    | Foo of Foo7167
    | Bar

[<RequireQualifiedAccess>]
module Foo7168 =
    let foo: Foo7168 = Foo7168.Foo Foo7167.foo

    let tryGetFoo (foo: Foo7168) : Foo7167 option =
        match foo with
        | Foo7168.Foo foo -> Some foo
        | Foo7168.Bar -> None
