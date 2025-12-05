namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo126 =
    | Foo of Foo125
    | Bar

[<RequireQualifiedAccess>]
module Foo126 =
    let foo: Foo126 = Foo126.Foo Foo125.foo

    let tryGetFoo (foo: Foo126) : Foo125 option =
        match foo with
        | Foo126.Foo foo -> Some foo
        | Foo126.Bar -> None
