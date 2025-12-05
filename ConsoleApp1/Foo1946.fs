namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1946 =
    | Foo of Foo1945
    | Bar

[<RequireQualifiedAccess>]
module Foo1946 =
    let foo: Foo1946 = Foo1946.Foo Foo1945.foo

    let tryGetFoo (foo: Foo1946) : Foo1945 option =
        match foo with
        | Foo1946.Foo foo -> Some foo
        | Foo1946.Bar -> None
