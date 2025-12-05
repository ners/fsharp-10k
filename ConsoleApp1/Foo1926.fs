namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1926 =
    | Foo of Foo1925
    | Bar

[<RequireQualifiedAccess>]
module Foo1926 =
    let foo: Foo1926 = Foo1926.Foo Foo1925.foo

    let tryGetFoo (foo: Foo1926) : Foo1925 option =
        match foo with
        | Foo1926.Foo foo -> Some foo
        | Foo1926.Bar -> None
