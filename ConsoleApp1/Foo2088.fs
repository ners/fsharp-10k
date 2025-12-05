namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2088 =
    | Foo of Foo2087
    | Bar

[<RequireQualifiedAccess>]
module Foo2088 =
    let foo: Foo2088 = Foo2088.Foo Foo2087.foo

    let tryGetFoo (foo: Foo2088) : Foo2087 option =
        match foo with
        | Foo2088.Foo foo -> Some foo
        | Foo2088.Bar -> None
