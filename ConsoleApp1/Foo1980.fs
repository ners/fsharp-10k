namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1980 =
    | Foo of Foo1979
    | Bar

[<RequireQualifiedAccess>]
module Foo1980 =
    let foo: Foo1980 = Foo1980.Foo Foo1979.foo

    let tryGetFoo (foo: Foo1980) : Foo1979 option =
        match foo with
        | Foo1980.Foo foo -> Some foo
        | Foo1980.Bar -> None
