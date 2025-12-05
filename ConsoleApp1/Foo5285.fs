namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5285 =
    | Foo of Foo5284
    | Bar

[<RequireQualifiedAccess>]
module Foo5285 =
    let foo: Foo5285 = Foo5285.Foo Foo5284.foo

    let tryGetFoo (foo: Foo5285) : Foo5284 option =
        match foo with
        | Foo5285.Foo foo -> Some foo
        | Foo5285.Bar -> None
