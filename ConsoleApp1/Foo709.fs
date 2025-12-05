namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo709 =
    | Foo of Foo708
    | Bar

[<RequireQualifiedAccess>]
module Foo709 =
    let foo: Foo709 = Foo709.Foo Foo708.foo

    let tryGetFoo (foo: Foo709) : Foo708 option =
        match foo with
        | Foo709.Foo foo -> Some foo
        | Foo709.Bar -> None
