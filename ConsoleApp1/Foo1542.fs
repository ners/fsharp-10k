namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1542 =
    | Foo of Foo1541
    | Bar

[<RequireQualifiedAccess>]
module Foo1542 =
    let foo: Foo1542 = Foo1542.Foo Foo1541.foo

    let tryGetFoo (foo: Foo1542) : Foo1541 option =
        match foo with
        | Foo1542.Foo foo -> Some foo
        | Foo1542.Bar -> None
