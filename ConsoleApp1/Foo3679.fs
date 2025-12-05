namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3679 =
    | Foo of Foo3678
    | Bar

[<RequireQualifiedAccess>]
module Foo3679 =
    let foo: Foo3679 = Foo3679.Foo Foo3678.foo

    let tryGetFoo (foo: Foo3679) : Foo3678 option =
        match foo with
        | Foo3679.Foo foo -> Some foo
        | Foo3679.Bar -> None
