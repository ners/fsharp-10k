namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7299 =
    | Foo of Foo7298
    | Bar

[<RequireQualifiedAccess>]
module Foo7299 =
    let foo: Foo7299 = Foo7299.Foo Foo7298.foo

    let tryGetFoo (foo: Foo7299) : Foo7298 option =
        match foo with
        | Foo7299.Foo foo -> Some foo
        | Foo7299.Bar -> None
