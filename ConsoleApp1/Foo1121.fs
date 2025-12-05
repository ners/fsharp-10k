namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1121 =
    | Foo of Foo1120
    | Bar

[<RequireQualifiedAccess>]
module Foo1121 =
    let foo: Foo1121 = Foo1121.Foo Foo1120.foo

    let tryGetFoo (foo: Foo1121) : Foo1120 option =
        match foo with
        | Foo1121.Foo foo -> Some foo
        | Foo1121.Bar -> None
