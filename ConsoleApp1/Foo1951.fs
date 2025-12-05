namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1951 =
    | Foo of Foo1950
    | Bar

[<RequireQualifiedAccess>]
module Foo1951 =
    let foo: Foo1951 = Foo1951.Foo Foo1950.foo

    let tryGetFoo (foo: Foo1951) : Foo1950 option =
        match foo with
        | Foo1951.Foo foo -> Some foo
        | Foo1951.Bar -> None
