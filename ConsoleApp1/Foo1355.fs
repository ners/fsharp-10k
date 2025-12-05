namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1355 =
    | Foo of Foo1354
    | Bar

[<RequireQualifiedAccess>]
module Foo1355 =
    let foo: Foo1355 = Foo1355.Foo Foo1354.foo

    let tryGetFoo (foo: Foo1355) : Foo1354 option =
        match foo with
        | Foo1355.Foo foo -> Some foo
        | Foo1355.Bar -> None
