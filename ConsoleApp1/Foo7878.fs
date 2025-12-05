namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7878 =
    | Foo of Foo7877
    | Bar

[<RequireQualifiedAccess>]
module Foo7878 =
    let foo: Foo7878 = Foo7878.Foo Foo7877.foo

    let tryGetFoo (foo: Foo7878) : Foo7877 option =
        match foo with
        | Foo7878.Foo foo -> Some foo
        | Foo7878.Bar -> None
