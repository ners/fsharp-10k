namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7650 =
    | Foo of Foo7649
    | Bar

[<RequireQualifiedAccess>]
module Foo7650 =
    let foo: Foo7650 = Foo7650.Foo Foo7649.foo

    let tryGetFoo (foo: Foo7650) : Foo7649 option =
        match foo with
        | Foo7650.Foo foo -> Some foo
        | Foo7650.Bar -> None
