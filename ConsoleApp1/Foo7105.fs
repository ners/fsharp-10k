namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7105 =
    | Foo of Foo7104
    | Bar

[<RequireQualifiedAccess>]
module Foo7105 =
    let foo: Foo7105 = Foo7105.Foo Foo7104.foo

    let tryGetFoo (foo: Foo7105) : Foo7104 option =
        match foo with
        | Foo7105.Foo foo -> Some foo
        | Foo7105.Bar -> None
