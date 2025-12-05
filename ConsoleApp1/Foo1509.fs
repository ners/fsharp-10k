namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1509 =
    | Foo of Foo1508
    | Bar

[<RequireQualifiedAccess>]
module Foo1509 =
    let foo: Foo1509 = Foo1509.Foo Foo1508.foo

    let tryGetFoo (foo: Foo1509) : Foo1508 option =
        match foo with
        | Foo1509.Foo foo -> Some foo
        | Foo1509.Bar -> None
