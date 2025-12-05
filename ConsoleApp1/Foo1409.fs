namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1409 =
    | Foo of Foo1408
    | Bar

[<RequireQualifiedAccess>]
module Foo1409 =
    let foo: Foo1409 = Foo1409.Foo Foo1408.foo

    let tryGetFoo (foo: Foo1409) : Foo1408 option =
        match foo with
        | Foo1409.Foo foo -> Some foo
        | Foo1409.Bar -> None
