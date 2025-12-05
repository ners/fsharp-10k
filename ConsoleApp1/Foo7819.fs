namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7819 =
    | Foo of Foo7818
    | Bar

[<RequireQualifiedAccess>]
module Foo7819 =
    let foo: Foo7819 = Foo7819.Foo Foo7818.foo

    let tryGetFoo (foo: Foo7819) : Foo7818 option =
        match foo with
        | Foo7819.Foo foo -> Some foo
        | Foo7819.Bar -> None
