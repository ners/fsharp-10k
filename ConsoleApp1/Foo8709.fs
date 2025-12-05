namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8709 =
    | Foo of Foo8708
    | Bar

[<RequireQualifiedAccess>]
module Foo8709 =
    let foo: Foo8709 = Foo8709.Foo Foo8708.foo

    let tryGetFoo (foo: Foo8709) : Foo8708 option =
        match foo with
        | Foo8709.Foo foo -> Some foo
        | Foo8709.Bar -> None
