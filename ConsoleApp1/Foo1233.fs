namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1233 =
    | Foo of Foo1232
    | Bar

[<RequireQualifiedAccess>]
module Foo1233 =
    let foo: Foo1233 = Foo1233.Foo Foo1232.foo

    let tryGetFoo (foo: Foo1233) : Foo1232 option =
        match foo with
        | Foo1233.Foo foo -> Some foo
        | Foo1233.Bar -> None
