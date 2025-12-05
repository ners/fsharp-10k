namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7311 =
    | Foo of Foo7310
    | Bar

[<RequireQualifiedAccess>]
module Foo7311 =
    let foo: Foo7311 = Foo7311.Foo Foo7310.foo

    let tryGetFoo (foo: Foo7311) : Foo7310 option =
        match foo with
        | Foo7311.Foo foo -> Some foo
        | Foo7311.Bar -> None
