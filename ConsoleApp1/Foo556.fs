namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo556 =
    | Foo of Foo555
    | Bar

[<RequireQualifiedAccess>]
module Foo556 =
    let foo: Foo556 = Foo556.Foo Foo555.foo

    let tryGetFoo (foo: Foo556) : Foo555 option =
        match foo with
        | Foo556.Foo foo -> Some foo
        | Foo556.Bar -> None
