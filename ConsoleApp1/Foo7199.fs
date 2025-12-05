namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7199 =
    | Foo of Foo7198
    | Bar

[<RequireQualifiedAccess>]
module Foo7199 =
    let foo: Foo7199 = Foo7199.Foo Foo7198.foo

    let tryGetFoo (foo: Foo7199) : Foo7198 option =
        match foo with
        | Foo7199.Foo foo -> Some foo
        | Foo7199.Bar -> None
