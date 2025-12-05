namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1365 =
    | Foo of Foo1364
    | Bar

[<RequireQualifiedAccess>]
module Foo1365 =
    let foo: Foo1365 = Foo1365.Foo Foo1364.foo

    let tryGetFoo (foo: Foo1365) : Foo1364 option =
        match foo with
        | Foo1365.Foo foo -> Some foo
        | Foo1365.Bar -> None
