namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2065 =
    | Foo of Foo2064
    | Bar

[<RequireQualifiedAccess>]
module Foo2065 =
    let foo: Foo2065 = Foo2065.Foo Foo2064.foo

    let tryGetFoo (foo: Foo2065) : Foo2064 option =
        match foo with
        | Foo2065.Foo foo -> Some foo
        | Foo2065.Bar -> None
