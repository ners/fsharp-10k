namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7234 =
    | Foo of Foo7233
    | Bar

[<RequireQualifiedAccess>]
module Foo7234 =
    let foo: Foo7234 = Foo7234.Foo Foo7233.foo

    let tryGetFoo (foo: Foo7234) : Foo7233 option =
        match foo with
        | Foo7234.Foo foo -> Some foo
        | Foo7234.Bar -> None
