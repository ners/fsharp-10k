namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo264 =
    | Foo of Foo263
    | Bar

[<RequireQualifiedAccess>]
module Foo264 =
    let foo: Foo264 = Foo264.Foo Foo263.foo

    let tryGetFoo (foo: Foo264) : Foo263 option =
        match foo with
        | Foo264.Foo foo -> Some foo
        | Foo264.Bar -> None
