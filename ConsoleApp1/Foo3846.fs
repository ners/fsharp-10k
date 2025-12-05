namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3846 =
    | Foo of Foo3845
    | Bar

[<RequireQualifiedAccess>]
module Foo3846 =
    let foo: Foo3846 = Foo3846.Foo Foo3845.foo

    let tryGetFoo (foo: Foo3846) : Foo3845 option =
        match foo with
        | Foo3846.Foo foo -> Some foo
        | Foo3846.Bar -> None
