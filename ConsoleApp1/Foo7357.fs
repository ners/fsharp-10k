namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7357 =
    | Foo of Foo7356
    | Bar

[<RequireQualifiedAccess>]
module Foo7357 =
    let foo: Foo7357 = Foo7357.Foo Foo7356.foo

    let tryGetFoo (foo: Foo7357) : Foo7356 option =
        match foo with
        | Foo7357.Foo foo -> Some foo
        | Foo7357.Bar -> None
