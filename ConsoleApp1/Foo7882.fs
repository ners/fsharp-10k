namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7882 =
    | Foo of Foo7881
    | Bar

[<RequireQualifiedAccess>]
module Foo7882 =
    let foo: Foo7882 = Foo7882.Foo Foo7881.foo

    let tryGetFoo (foo: Foo7882) : Foo7881 option =
        match foo with
        | Foo7882.Foo foo -> Some foo
        | Foo7882.Bar -> None
