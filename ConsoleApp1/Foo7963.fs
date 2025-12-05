namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7963 =
    | Foo of Foo7962
    | Bar

[<RequireQualifiedAccess>]
module Foo7963 =
    let foo: Foo7963 = Foo7963.Foo Foo7962.foo

    let tryGetFoo (foo: Foo7963) : Foo7962 option =
        match foo with
        | Foo7963.Foo foo -> Some foo
        | Foo7963.Bar -> None
