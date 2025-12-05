namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8644 =
    | Foo of Foo8643
    | Bar

[<RequireQualifiedAccess>]
module Foo8644 =
    let foo: Foo8644 = Foo8644.Foo Foo8643.foo

    let tryGetFoo (foo: Foo8644) : Foo8643 option =
        match foo with
        | Foo8644.Foo foo -> Some foo
        | Foo8644.Bar -> None
