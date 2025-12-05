namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1392 =
    | Foo of Foo1391
    | Bar

[<RequireQualifiedAccess>]
module Foo1392 =
    let foo: Foo1392 = Foo1392.Foo Foo1391.foo

    let tryGetFoo (foo: Foo1392) : Foo1391 option =
        match foo with
        | Foo1392.Foo foo -> Some foo
        | Foo1392.Bar -> None
