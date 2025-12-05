namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7300 =
    | Foo of Foo7299
    | Bar

[<RequireQualifiedAccess>]
module Foo7300 =
    let foo: Foo7300 = Foo7300.Foo Foo7299.foo

    let tryGetFoo (foo: Foo7300) : Foo7299 option =
        match foo with
        | Foo7300.Foo foo -> Some foo
        | Foo7300.Bar -> None
