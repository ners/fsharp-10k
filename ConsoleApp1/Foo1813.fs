namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1813 =
    | Foo of Foo1812
    | Bar

[<RequireQualifiedAccess>]
module Foo1813 =
    let foo: Foo1813 = Foo1813.Foo Foo1812.foo

    let tryGetFoo (foo: Foo1813) : Foo1812 option =
        match foo with
        | Foo1813.Foo foo -> Some foo
        | Foo1813.Bar -> None
