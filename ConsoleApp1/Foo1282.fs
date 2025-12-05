namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1282 =
    | Foo of Foo1281
    | Bar

[<RequireQualifiedAccess>]
module Foo1282 =
    let foo: Foo1282 = Foo1282.Foo Foo1281.foo

    let tryGetFoo (foo: Foo1282) : Foo1281 option =
        match foo with
        | Foo1282.Foo foo -> Some foo
        | Foo1282.Bar -> None
