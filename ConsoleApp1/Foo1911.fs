namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1911 =
    | Foo of Foo1910
    | Bar

[<RequireQualifiedAccess>]
module Foo1911 =
    let foo: Foo1911 = Foo1911.Foo Foo1910.foo

    let tryGetFoo (foo: Foo1911) : Foo1910 option =
        match foo with
        | Foo1911.Foo foo -> Some foo
        | Foo1911.Bar -> None
