namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7982 =
    | Foo of Foo7981
    | Bar

[<RequireQualifiedAccess>]
module Foo7982 =
    let foo: Foo7982 = Foo7982.Foo Foo7981.foo

    let tryGetFoo (foo: Foo7982) : Foo7981 option =
        match foo with
        | Foo7982.Foo foo -> Some foo
        | Foo7982.Bar -> None
