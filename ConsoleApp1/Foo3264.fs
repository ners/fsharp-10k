namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3264 =
    | Foo of Foo3263
    | Bar

[<RequireQualifiedAccess>]
module Foo3264 =
    let foo: Foo3264 = Foo3264.Foo Foo3263.foo

    let tryGetFoo (foo: Foo3264) : Foo3263 option =
        match foo with
        | Foo3264.Foo foo -> Some foo
        | Foo3264.Bar -> None
