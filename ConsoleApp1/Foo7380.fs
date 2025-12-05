namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7380 =
    | Foo of Foo7379
    | Bar

[<RequireQualifiedAccess>]
module Foo7380 =
    let foo: Foo7380 = Foo7380.Foo Foo7379.foo

    let tryGetFoo (foo: Foo7380) : Foo7379 option =
        match foo with
        | Foo7380.Foo foo -> Some foo
        | Foo7380.Bar -> None
