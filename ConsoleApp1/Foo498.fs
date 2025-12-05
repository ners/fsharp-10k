namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo498 =
    | Foo of Foo497
    | Bar

[<RequireQualifiedAccess>]
module Foo498 =
    let foo: Foo498 = Foo498.Foo Foo497.foo

    let tryGetFoo (foo: Foo498) : Foo497 option =
        match foo with
        | Foo498.Foo foo -> Some foo
        | Foo498.Bar -> None
