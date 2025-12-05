namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1383 =
    | Foo of Foo1382
    | Bar

[<RequireQualifiedAccess>]
module Foo1383 =
    let foo: Foo1383 = Foo1383.Foo Foo1382.foo

    let tryGetFoo (foo: Foo1383) : Foo1382 option =
        match foo with
        | Foo1383.Foo foo -> Some foo
        | Foo1383.Bar -> None
