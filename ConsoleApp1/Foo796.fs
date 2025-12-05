namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo796 =
    | Foo of Foo795
    | Bar

[<RequireQualifiedAccess>]
module Foo796 =
    let foo: Foo796 = Foo796.Foo Foo795.foo

    let tryGetFoo (foo: Foo796) : Foo795 option =
        match foo with
        | Foo796.Foo foo -> Some foo
        | Foo796.Bar -> None
