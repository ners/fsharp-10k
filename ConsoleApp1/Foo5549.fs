namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5549 =
    | Foo of Foo5548
    | Bar

[<RequireQualifiedAccess>]
module Foo5549 =
    let foo: Foo5549 = Foo5549.Foo Foo5548.foo

    let tryGetFoo (foo: Foo5549) : Foo5548 option =
        match foo with
        | Foo5549.Foo foo -> Some foo
        | Foo5549.Bar -> None
