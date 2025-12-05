namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1295 =
    | Foo of Foo1294
    | Bar

[<RequireQualifiedAccess>]
module Foo1295 =
    let foo: Foo1295 = Foo1295.Foo Foo1294.foo

    let tryGetFoo (foo: Foo1295) : Foo1294 option =
        match foo with
        | Foo1295.Foo foo -> Some foo
        | Foo1295.Bar -> None
