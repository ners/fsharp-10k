namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8470 =
    | Foo of Foo8469
    | Bar

[<RequireQualifiedAccess>]
module Foo8470 =
    let foo: Foo8470 = Foo8470.Foo Foo8469.foo

    let tryGetFoo (foo: Foo8470) : Foo8469 option =
        match foo with
        | Foo8470.Foo foo -> Some foo
        | Foo8470.Bar -> None
