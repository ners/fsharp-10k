namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5286 =
    | Foo of Foo5285
    | Bar

[<RequireQualifiedAccess>]
module Foo5286 =
    let foo: Foo5286 = Foo5286.Foo Foo5285.foo

    let tryGetFoo (foo: Foo5286) : Foo5285 option =
        match foo with
        | Foo5286.Foo foo -> Some foo
        | Foo5286.Bar -> None
