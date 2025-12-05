namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8516 =
    | Foo of Foo8515
    | Bar

[<RequireQualifiedAccess>]
module Foo8516 =
    let foo: Foo8516 = Foo8516.Foo Foo8515.foo

    let tryGetFoo (foo: Foo8516) : Foo8515 option =
        match foo with
        | Foo8516.Foo foo -> Some foo
        | Foo8516.Bar -> None
