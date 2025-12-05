namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1457 =
    | Foo of Foo1456
    | Bar

[<RequireQualifiedAccess>]
module Foo1457 =
    let foo: Foo1457 = Foo1457.Foo Foo1456.foo

    let tryGetFoo (foo: Foo1457) : Foo1456 option =
        match foo with
        | Foo1457.Foo foo -> Some foo
        | Foo1457.Bar -> None
