namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1404 =
    | Foo of Foo1403
    | Bar

[<RequireQualifiedAccess>]
module Foo1404 =
    let foo: Foo1404 = Foo1404.Foo Foo1403.foo

    let tryGetFoo (foo: Foo1404) : Foo1403 option =
        match foo with
        | Foo1404.Foo foo -> Some foo
        | Foo1404.Bar -> None
