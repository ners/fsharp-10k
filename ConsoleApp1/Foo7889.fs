namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7889 =
    | Foo of Foo7888
    | Bar

[<RequireQualifiedAccess>]
module Foo7889 =
    let foo: Foo7889 = Foo7889.Foo Foo7888.foo

    let tryGetFoo (foo: Foo7889) : Foo7888 option =
        match foo with
        | Foo7889.Foo foo -> Some foo
        | Foo7889.Bar -> None
