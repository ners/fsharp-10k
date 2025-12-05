namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1280 =
    | Foo of Foo1279
    | Bar

[<RequireQualifiedAccess>]
module Foo1280 =
    let foo: Foo1280 = Foo1280.Foo Foo1279.foo

    let tryGetFoo (foo: Foo1280) : Foo1279 option =
        match foo with
        | Foo1280.Foo foo -> Some foo
        | Foo1280.Bar -> None
