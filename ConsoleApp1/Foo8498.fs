namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8498 =
    | Foo of Foo8497
    | Bar

[<RequireQualifiedAccess>]
module Foo8498 =
    let foo: Foo8498 = Foo8498.Foo Foo8497.foo

    let tryGetFoo (foo: Foo8498) : Foo8497 option =
        match foo with
        | Foo8498.Foo foo -> Some foo
        | Foo8498.Bar -> None
