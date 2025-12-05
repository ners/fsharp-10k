namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1568 =
    | Foo of Foo1567
    | Bar

[<RequireQualifiedAccess>]
module Foo1568 =
    let foo: Foo1568 = Foo1568.Foo Foo1567.foo

    let tryGetFoo (foo: Foo1568) : Foo1567 option =
        match foo with
        | Foo1568.Foo foo -> Some foo
        | Foo1568.Bar -> None
