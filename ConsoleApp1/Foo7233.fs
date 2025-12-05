namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7233 =
    | Foo of Foo7232
    | Bar

[<RequireQualifiedAccess>]
module Foo7233 =
    let foo: Foo7233 = Foo7233.Foo Foo7232.foo

    let tryGetFoo (foo: Foo7233) : Foo7232 option =
        match foo with
        | Foo7233.Foo foo -> Some foo
        | Foo7233.Bar -> None
