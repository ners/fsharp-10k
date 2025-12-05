namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1567 =
    | Foo of Foo1566
    | Bar

[<RequireQualifiedAccess>]
module Foo1567 =
    let foo: Foo1567 = Foo1567.Foo Foo1566.foo

    let tryGetFoo (foo: Foo1567) : Foo1566 option =
        match foo with
        | Foo1567.Foo foo -> Some foo
        | Foo1567.Bar -> None
