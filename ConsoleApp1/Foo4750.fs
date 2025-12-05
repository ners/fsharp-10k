namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4750 =
    | Foo of Foo4749
    | Bar

[<RequireQualifiedAccess>]
module Foo4750 =
    let foo: Foo4750 = Foo4750.Foo Foo4749.foo

    let tryGetFoo (foo: Foo4750) : Foo4749 option =
        match foo with
        | Foo4750.Foo foo -> Some foo
        | Foo4750.Bar -> None
