namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1251 =
    | Foo of Foo1250
    | Bar

[<RequireQualifiedAccess>]
module Foo1251 =
    let foo: Foo1251 = Foo1251.Foo Foo1250.foo

    let tryGetFoo (foo: Foo1251) : Foo1250 option =
        match foo with
        | Foo1251.Foo foo -> Some foo
        | Foo1251.Bar -> None
