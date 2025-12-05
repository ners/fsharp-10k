namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1614 =
    | Foo of Foo1613
    | Bar

[<RequireQualifiedAccess>]
module Foo1614 =
    let foo: Foo1614 = Foo1614.Foo Foo1613.foo

    let tryGetFoo (foo: Foo1614) : Foo1613 option =
        match foo with
        | Foo1614.Foo foo -> Some foo
        | Foo1614.Bar -> None
