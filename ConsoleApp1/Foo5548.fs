namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5548 =
    | Foo of Foo5547
    | Bar

[<RequireQualifiedAccess>]
module Foo5548 =
    let foo: Foo5548 = Foo5548.Foo Foo5547.foo

    let tryGetFoo (foo: Foo5548) : Foo5547 option =
        match foo with
        | Foo5548.Foo foo -> Some foo
        | Foo5548.Bar -> None
