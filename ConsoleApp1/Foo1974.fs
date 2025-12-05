namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1974 =
    | Foo of Foo1973
    | Bar

[<RequireQualifiedAccess>]
module Foo1974 =
    let foo: Foo1974 = Foo1974.Foo Foo1973.foo

    let tryGetFoo (foo: Foo1974) : Foo1973 option =
        match foo with
        | Foo1974.Foo foo -> Some foo
        | Foo1974.Bar -> None
