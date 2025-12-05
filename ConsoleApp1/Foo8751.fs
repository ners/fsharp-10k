namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8751 =
    | Foo of Foo8750
    | Bar

[<RequireQualifiedAccess>]
module Foo8751 =
    let foo: Foo8751 = Foo8751.Foo Foo8750.foo

    let tryGetFoo (foo: Foo8751) : Foo8750 option =
        match foo with
        | Foo8751.Foo foo -> Some foo
        | Foo8751.Bar -> None
