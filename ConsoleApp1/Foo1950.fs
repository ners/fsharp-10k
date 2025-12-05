namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1950 =
    | Foo of Foo1949
    | Bar

[<RequireQualifiedAccess>]
module Foo1950 =
    let foo: Foo1950 = Foo1950.Foo Foo1949.foo

    let tryGetFoo (foo: Foo1950) : Foo1949 option =
        match foo with
        | Foo1950.Foo foo -> Some foo
        | Foo1950.Bar -> None
