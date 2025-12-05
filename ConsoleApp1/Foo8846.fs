namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8846 =
    | Foo of Foo8845
    | Bar

[<RequireQualifiedAccess>]
module Foo8846 =
    let foo: Foo8846 = Foo8846.Foo Foo8845.foo

    let tryGetFoo (foo: Foo8846) : Foo8845 option =
        match foo with
        | Foo8846.Foo foo -> Some foo
        | Foo8846.Bar -> None
