namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1469 =
    | Foo of Foo1468
    | Bar

[<RequireQualifiedAccess>]
module Foo1469 =
    let foo: Foo1469 = Foo1469.Foo Foo1468.foo

    let tryGetFoo (foo: Foo1469) : Foo1468 option =
        match foo with
        | Foo1469.Foo foo -> Some foo
        | Foo1469.Bar -> None
