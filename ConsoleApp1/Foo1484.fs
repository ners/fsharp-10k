namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1484 =
    | Foo of Foo1483
    | Bar

[<RequireQualifiedAccess>]
module Foo1484 =
    let foo: Foo1484 = Foo1484.Foo Foo1483.foo

    let tryGetFoo (foo: Foo1484) : Foo1483 option =
        match foo with
        | Foo1484.Foo foo -> Some foo
        | Foo1484.Bar -> None
