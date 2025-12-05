namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1124 =
    | Foo of Foo1123
    | Bar

[<RequireQualifiedAccess>]
module Foo1124 =
    let foo: Foo1124 = Foo1124.Foo Foo1123.foo

    let tryGetFoo (foo: Foo1124) : Foo1123 option =
        match foo with
        | Foo1124.Foo foo -> Some foo
        | Foo1124.Bar -> None
