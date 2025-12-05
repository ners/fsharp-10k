namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1908 =
    | Foo of Foo1907
    | Bar

[<RequireQualifiedAccess>]
module Foo1908 =
    let foo: Foo1908 = Foo1908.Foo Foo1907.foo

    let tryGetFoo (foo: Foo1908) : Foo1907 option =
        match foo with
        | Foo1908.Foo foo -> Some foo
        | Foo1908.Bar -> None
