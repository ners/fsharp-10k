namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8435 =
    | Foo of Foo8434
    | Bar

[<RequireQualifiedAccess>]
module Foo8435 =
    let foo: Foo8435 = Foo8435.Foo Foo8434.foo

    let tryGetFoo (foo: Foo8435) : Foo8434 option =
        match foo with
        | Foo8435.Foo foo -> Some foo
        | Foo8435.Bar -> None
