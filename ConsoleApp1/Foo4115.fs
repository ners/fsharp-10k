namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4115 =
    | Foo of Foo4114
    | Bar

[<RequireQualifiedAccess>]
module Foo4115 =
    let foo: Foo4115 = Foo4115.Foo Foo4114.foo

    let tryGetFoo (foo: Foo4115) : Foo4114 option =
        match foo with
        | Foo4115.Foo foo -> Some foo
        | Foo4115.Bar -> None
