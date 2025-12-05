namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2401 =
    | Foo of Foo2400
    | Bar

[<RequireQualifiedAccess>]
module Foo2401 =
    let foo: Foo2401 = Foo2401.Foo Foo2400.foo

    let tryGetFoo (foo: Foo2401) : Foo2400 option =
        match foo with
        | Foo2401.Foo foo -> Some foo
        | Foo2401.Bar -> None
