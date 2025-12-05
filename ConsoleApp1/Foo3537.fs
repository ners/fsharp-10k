namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3537 =
    | Foo of Foo3536
    | Bar

[<RequireQualifiedAccess>]
module Foo3537 =
    let foo: Foo3537 = Foo3537.Foo Foo3536.foo

    let tryGetFoo (foo: Foo3537) : Foo3536 option =
        match foo with
        | Foo3537.Foo foo -> Some foo
        | Foo3537.Bar -> None
