namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3536 =
    | Foo of Foo3535
    | Bar

[<RequireQualifiedAccess>]
module Foo3536 =
    let foo: Foo3536 = Foo3536.Foo Foo3535.foo

    let tryGetFoo (foo: Foo3536) : Foo3535 option =
        match foo with
        | Foo3536.Foo foo -> Some foo
        | Foo3536.Bar -> None
