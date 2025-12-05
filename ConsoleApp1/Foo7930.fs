namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7930 =
    | Foo of Foo7929
    | Bar

[<RequireQualifiedAccess>]
module Foo7930 =
    let foo: Foo7930 = Foo7930.Foo Foo7929.foo

    let tryGetFoo (foo: Foo7930) : Foo7929 option =
        match foo with
        | Foo7930.Foo foo -> Some foo
        | Foo7930.Bar -> None
