namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1089 =
    | Foo of Foo1088
    | Bar

[<RequireQualifiedAccess>]
module Foo1089 =
    let foo: Foo1089 = Foo1089.Foo Foo1088.foo

    let tryGetFoo (foo: Foo1089) : Foo1088 option =
        match foo with
        | Foo1089.Foo foo -> Some foo
        | Foo1089.Bar -> None
