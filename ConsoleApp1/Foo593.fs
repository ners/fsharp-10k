namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo593 =
    | Foo of Foo592
    | Bar

[<RequireQualifiedAccess>]
module Foo593 =
    let foo: Foo593 = Foo593.Foo Foo592.foo

    let tryGetFoo (foo: Foo593) : Foo592 option =
        match foo with
        | Foo593.Foo foo -> Some foo
        | Foo593.Bar -> None
