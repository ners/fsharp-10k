namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7983 =
    | Foo of Foo7982
    | Bar

[<RequireQualifiedAccess>]
module Foo7983 =
    let foo: Foo7983 = Foo7983.Foo Foo7982.foo

    let tryGetFoo (foo: Foo7983) : Foo7982 option =
        match foo with
        | Foo7983.Foo foo -> Some foo
        | Foo7983.Bar -> None
