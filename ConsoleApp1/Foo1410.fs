namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1410 =
    | Foo of Foo1409
    | Bar

[<RequireQualifiedAccess>]
module Foo1410 =
    let foo: Foo1410 = Foo1410.Foo Foo1409.foo

    let tryGetFoo (foo: Foo1410) : Foo1409 option =
        match foo with
        | Foo1410.Foo foo -> Some foo
        | Foo1410.Bar -> None
