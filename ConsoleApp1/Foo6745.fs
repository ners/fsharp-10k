namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6745 =
    | Foo of Foo6744
    | Bar

[<RequireQualifiedAccess>]
module Foo6745 =
    let foo: Foo6745 = Foo6745.Foo Foo6744.foo

    let tryGetFoo (foo: Foo6745) : Foo6744 option =
        match foo with
        | Foo6745.Foo foo -> Some foo
        | Foo6745.Bar -> None
