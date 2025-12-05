namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1234 =
    | Foo of Foo1233
    | Bar

[<RequireQualifiedAccess>]
module Foo1234 =
    let foo: Foo1234 = Foo1234.Foo Foo1233.foo

    let tryGetFoo (foo: Foo1234) : Foo1233 option =
        match foo with
        | Foo1234.Foo foo -> Some foo
        | Foo1234.Bar -> None
