namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1533 =
    | Foo of Foo1532
    | Bar

[<RequireQualifiedAccess>]
module Foo1533 =
    let foo: Foo1533 = Foo1533.Foo Foo1532.foo

    let tryGetFoo (foo: Foo1533) : Foo1532 option =
        match foo with
        | Foo1533.Foo foo -> Some foo
        | Foo1533.Bar -> None
