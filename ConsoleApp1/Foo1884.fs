namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1884 =
    | Foo of Foo1883
    | Bar

[<RequireQualifiedAccess>]
module Foo1884 =
    let foo: Foo1884 = Foo1884.Foo Foo1883.foo

    let tryGetFoo (foo: Foo1884) : Foo1883 option =
        match foo with
        | Foo1884.Foo foo -> Some foo
        | Foo1884.Bar -> None
