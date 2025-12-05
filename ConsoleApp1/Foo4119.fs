namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4119 =
    | Foo of Foo4118
    | Bar

[<RequireQualifiedAccess>]
module Foo4119 =
    let foo: Foo4119 = Foo4119.Foo Foo4118.foo

    let tryGetFoo (foo: Foo4119) : Foo4118 option =
        match foo with
        | Foo4119.Foo foo -> Some foo
        | Foo4119.Bar -> None
