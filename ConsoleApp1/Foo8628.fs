namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8628 =
    | Foo of Foo8627
    | Bar

[<RequireQualifiedAccess>]
module Foo8628 =
    let foo: Foo8628 = Foo8628.Foo Foo8627.foo

    let tryGetFoo (foo: Foo8628) : Foo8627 option =
        match foo with
        | Foo8628.Foo foo -> Some foo
        | Foo8628.Bar -> None
