namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4118 =
    | Foo of Foo4117
    | Bar

[<RequireQualifiedAccess>]
module Foo4118 =
    let foo: Foo4118 = Foo4118.Foo Foo4117.foo

    let tryGetFoo (foo: Foo4118) : Foo4117 option =
        match foo with
        | Foo4118.Foo foo -> Some foo
        | Foo4118.Bar -> None
