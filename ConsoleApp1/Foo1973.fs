namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1973 =
    | Foo of Foo1972
    | Bar

[<RequireQualifiedAccess>]
module Foo1973 =
    let foo: Foo1973 = Foo1973.Foo Foo1972.foo

    let tryGetFoo (foo: Foo1973) : Foo1972 option =
        match foo with
        | Foo1973.Foo foo -> Some foo
        | Foo1973.Bar -> None
