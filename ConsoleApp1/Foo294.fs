namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo294 =
    | Foo of Foo293
    | Bar

[<RequireQualifiedAccess>]
module Foo294 =
    let foo: Foo294 = Foo294.Foo Foo293.foo

    let tryGetFoo (foo: Foo294) : Foo293 option =
        match foo with
        | Foo294.Foo foo -> Some foo
        | Foo294.Bar -> None
