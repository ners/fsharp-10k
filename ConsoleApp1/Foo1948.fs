namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1948 =
    | Foo of Foo1947
    | Bar

[<RequireQualifiedAccess>]
module Foo1948 =
    let foo: Foo1948 = Foo1948.Foo Foo1947.foo

    let tryGetFoo (foo: Foo1948) : Foo1947 option =
        match foo with
        | Foo1948.Foo foo -> Some foo
        | Foo1948.Bar -> None
