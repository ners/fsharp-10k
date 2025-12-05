namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo499 =
    | Foo of Foo498
    | Bar

[<RequireQualifiedAccess>]
module Foo499 =
    let foo: Foo499 = Foo499.Foo Foo498.foo

    let tryGetFoo (foo: Foo499) : Foo498 option =
        match foo with
        | Foo499.Foo foo -> Some foo
        | Foo499.Bar -> None
