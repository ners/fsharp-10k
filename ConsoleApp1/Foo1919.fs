namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1919 =
    | Foo of Foo1918
    | Bar

[<RequireQualifiedAccess>]
module Foo1919 =
    let foo: Foo1919 = Foo1919.Foo Foo1918.foo

    let tryGetFoo (foo: Foo1919) : Foo1918 option =
        match foo with
        | Foo1919.Foo foo -> Some foo
        | Foo1919.Bar -> None
