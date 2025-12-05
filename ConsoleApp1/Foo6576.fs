namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6576 =
    | Foo of Foo6575
    | Bar

[<RequireQualifiedAccess>]
module Foo6576 =
    let foo: Foo6576 = Foo6576.Foo Foo6575.foo

    let tryGetFoo (foo: Foo6576) : Foo6575 option =
        match foo with
        | Foo6576.Foo foo -> Some foo
        | Foo6576.Bar -> None
