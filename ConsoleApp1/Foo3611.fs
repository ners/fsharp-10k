namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3611 =
    | Foo of Foo3610
    | Bar

[<RequireQualifiedAccess>]
module Foo3611 =
    let foo: Foo3611 = Foo3611.Foo Foo3610.foo

    let tryGetFoo (foo: Foo3611) : Foo3610 option =
        match foo with
        | Foo3611.Foo foo -> Some foo
        | Foo3611.Bar -> None
