namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1370 =
    | Foo of Foo1369
    | Bar

[<RequireQualifiedAccess>]
module Foo1370 =
    let foo: Foo1370 = Foo1370.Foo Foo1369.foo

    let tryGetFoo (foo: Foo1370) : Foo1369 option =
        match foo with
        | Foo1370.Foo foo -> Some foo
        | Foo1370.Bar -> None
