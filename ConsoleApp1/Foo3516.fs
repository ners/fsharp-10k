namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3516 =
    | Foo of Foo3515
    | Bar

[<RequireQualifiedAccess>]
module Foo3516 =
    let foo: Foo3516 = Foo3516.Foo Foo3515.foo

    let tryGetFoo (foo: Foo3516) : Foo3515 option =
        match foo with
        | Foo3516.Foo foo -> Some foo
        | Foo3516.Bar -> None
