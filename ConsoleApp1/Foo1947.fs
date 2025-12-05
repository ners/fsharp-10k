namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1947 =
    | Foo of Foo1946
    | Bar

[<RequireQualifiedAccess>]
module Foo1947 =
    let foo: Foo1947 = Foo1947.Foo Foo1946.foo

    let tryGetFoo (foo: Foo1947) : Foo1946 option =
        match foo with
        | Foo1947.Foo foo -> Some foo
        | Foo1947.Bar -> None
