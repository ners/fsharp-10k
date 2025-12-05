namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1352 =
    | Foo of Foo1351
    | Bar

[<RequireQualifiedAccess>]
module Foo1352 =
    let foo: Foo1352 = Foo1352.Foo Foo1351.foo

    let tryGetFoo (foo: Foo1352) : Foo1351 option =
        match foo with
        | Foo1352.Foo foo -> Some foo
        | Foo1352.Bar -> None
