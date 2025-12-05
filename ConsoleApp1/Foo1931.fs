namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1931 =
    | Foo of Foo1930
    | Bar

[<RequireQualifiedAccess>]
module Foo1931 =
    let foo: Foo1931 = Foo1931.Foo Foo1930.foo

    let tryGetFoo (foo: Foo1931) : Foo1930 option =
        match foo with
        | Foo1931.Foo foo -> Some foo
        | Foo1931.Bar -> None
