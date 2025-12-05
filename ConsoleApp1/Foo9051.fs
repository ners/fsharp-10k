namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9051 =
    | Foo of Foo9050
    | Bar

[<RequireQualifiedAccess>]
module Foo9051 =
    let foo: Foo9051 = Foo9051.Foo Foo9050.foo

    let tryGetFoo (foo: Foo9051) : Foo9050 option =
        match foo with
        | Foo9051.Foo foo -> Some foo
        | Foo9051.Bar -> None
