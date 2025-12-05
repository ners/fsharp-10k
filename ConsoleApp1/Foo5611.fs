namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5611 =
    | Foo of Foo5610
    | Bar

[<RequireQualifiedAccess>]
module Foo5611 =
    let foo: Foo5611 = Foo5611.Foo Foo5610.foo

    let tryGetFoo (foo: Foo5611) : Foo5610 option =
        match foo with
        | Foo5611.Foo foo -> Some foo
        | Foo5611.Bar -> None
