namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8657 =
    | Foo of Foo8656
    | Bar

[<RequireQualifiedAccess>]
module Foo8657 =
    let foo: Foo8657 = Foo8657.Foo Foo8656.foo

    let tryGetFoo (foo: Foo8657) : Foo8656 option =
        match foo with
        | Foo8657.Foo foo -> Some foo
        | Foo8657.Bar -> None
