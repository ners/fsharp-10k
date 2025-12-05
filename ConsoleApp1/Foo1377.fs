namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1377 =
    | Foo of Foo1376
    | Bar

[<RequireQualifiedAccess>]
module Foo1377 =
    let foo: Foo1377 = Foo1377.Foo Foo1376.foo

    let tryGetFoo (foo: Foo1377) : Foo1376 option =
        match foo with
        | Foo1377.Foo foo -> Some foo
        | Foo1377.Bar -> None
