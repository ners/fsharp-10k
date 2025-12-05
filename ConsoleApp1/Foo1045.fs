namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1045 =
    | Foo of Foo1044
    | Bar

[<RequireQualifiedAccess>]
module Foo1045 =
    let foo: Foo1045 = Foo1045.Foo Foo1044.foo

    let tryGetFoo (foo: Foo1045) : Foo1044 option =
        match foo with
        | Foo1045.Foo foo -> Some foo
        | Foo1045.Bar -> None
