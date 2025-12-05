namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8497 =
    | Foo of Foo8496
    | Bar

[<RequireQualifiedAccess>]
module Foo8497 =
    let foo: Foo8497 = Foo8497.Foo Foo8496.foo

    let tryGetFoo (foo: Foo8497) : Foo8496 option =
        match foo with
        | Foo8497.Foo foo -> Some foo
        | Foo8497.Bar -> None
