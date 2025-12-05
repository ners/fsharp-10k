namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7381 =
    | Foo of Foo7380
    | Bar

[<RequireQualifiedAccess>]
module Foo7381 =
    let foo: Foo7381 = Foo7381.Foo Foo7380.foo

    let tryGetFoo (foo: Foo7381) : Foo7380 option =
        match foo with
        | Foo7381.Foo foo -> Some foo
        | Foo7381.Bar -> None
