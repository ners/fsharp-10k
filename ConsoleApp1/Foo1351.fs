namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1351 =
    | Foo of Foo1350
    | Bar

[<RequireQualifiedAccess>]
module Foo1351 =
    let foo: Foo1351 = Foo1351.Foo Foo1350.foo

    let tryGetFoo (foo: Foo1351) : Foo1350 option =
        match foo with
        | Foo1351.Foo foo -> Some foo
        | Foo1351.Bar -> None
