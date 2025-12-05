namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6470 =
    | Foo of Foo6469
    | Bar

[<RequireQualifiedAccess>]
module Foo6470 =
    let foo: Foo6470 = Foo6470.Foo Foo6469.foo

    let tryGetFoo (foo: Foo6470) : Foo6469 option =
        match foo with
        | Foo6470.Foo foo -> Some foo
        | Foo6470.Bar -> None
