namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1479 =
    | Foo of Foo1478
    | Bar

[<RequireQualifiedAccess>]
module Foo1479 =
    let foo: Foo1479 = Foo1479.Foo Foo1478.foo

    let tryGetFoo (foo: Foo1479) : Foo1478 option =
        match foo with
        | Foo1479.Foo foo -> Some foo
        | Foo1479.Bar -> None
