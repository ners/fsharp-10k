namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4114 =
    | Foo of Foo4113
    | Bar

[<RequireQualifiedAccess>]
module Foo4114 =
    let foo: Foo4114 = Foo4114.Foo Foo4113.foo

    let tryGetFoo (foo: Foo4114) : Foo4113 option =
        match foo with
        | Foo4114.Foo foo -> Some foo
        | Foo4114.Bar -> None
