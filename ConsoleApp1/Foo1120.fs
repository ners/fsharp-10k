namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1120 =
    | Foo of Foo1119
    | Bar

[<RequireQualifiedAccess>]
module Foo1120 =
    let foo: Foo1120 = Foo1120.Foo Foo1119.foo

    let tryGetFoo (foo: Foo1120) : Foo1119 option =
        match foo with
        | Foo1120.Foo foo -> Some foo
        | Foo1120.Bar -> None
