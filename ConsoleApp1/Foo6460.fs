namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6460 =
    | Foo of Foo6459
    | Bar

[<RequireQualifiedAccess>]
module Foo6460 =
    let foo: Foo6460 = Foo6460.Foo Foo6459.foo

    let tryGetFoo (foo: Foo6460) : Foo6459 option =
        match foo with
        | Foo6460.Foo foo -> Some foo
        | Foo6460.Bar -> None
