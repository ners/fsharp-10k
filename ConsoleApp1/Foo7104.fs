namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7104 =
    | Foo of Foo7103
    | Bar

[<RequireQualifiedAccess>]
module Foo7104 =
    let foo: Foo7104 = Foo7104.Foo Foo7103.foo

    let tryGetFoo (foo: Foo7104) : Foo7103 option =
        match foo with
        | Foo7104.Foo foo -> Some foo
        | Foo7104.Bar -> None
