namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo535 =
    | Foo of Foo534
    | Bar

[<RequireQualifiedAccess>]
module Foo535 =
    let foo: Foo535 = Foo535.Foo Foo534.foo

    let tryGetFoo (foo: Foo535) : Foo534 option =
        match foo with
        | Foo535.Foo foo -> Some foo
        | Foo535.Bar -> None
