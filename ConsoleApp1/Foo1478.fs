namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1478 =
    | Foo of Foo1477
    | Bar

[<RequireQualifiedAccess>]
module Foo1478 =
    let foo: Foo1478 = Foo1478.Foo Foo1477.foo

    let tryGetFoo (foo: Foo1478) : Foo1477 option =
        match foo with
        | Foo1478.Foo foo -> Some foo
        | Foo1478.Bar -> None
