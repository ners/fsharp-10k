namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo597 =
    | Foo of Foo596
    | Bar

[<RequireQualifiedAccess>]
module Foo597 =
    let foo: Foo597 = Foo597.Foo Foo596.foo

    let tryGetFoo (foo: Foo597) : Foo596 option =
        match foo with
        | Foo597.Foo foo -> Some foo
        | Foo597.Bar -> None
