namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo265 =
    | Foo of Foo264
    | Bar

[<RequireQualifiedAccess>]
module Foo265 =
    let foo: Foo265 = Foo265.Foo Foo264.foo

    let tryGetFoo (foo: Foo265) : Foo264 option =
        match foo with
        | Foo265.Foo foo -> Some foo
        | Foo265.Bar -> None
