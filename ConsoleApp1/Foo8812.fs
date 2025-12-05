namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8812 =
    | Foo of Foo8811
    | Bar

[<RequireQualifiedAccess>]
module Foo8812 =
    let foo: Foo8812 = Foo8812.Foo Foo8811.foo

    let tryGetFoo (foo: Foo8812) : Foo8811 option =
        match foo with
        | Foo8812.Foo foo -> Some foo
        | Foo8812.Bar -> None
