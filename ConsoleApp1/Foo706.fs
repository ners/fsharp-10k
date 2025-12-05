namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo706 =
    | Foo of Foo705
    | Bar

[<RequireQualifiedAccess>]
module Foo706 =
    let foo: Foo706 = Foo706.Foo Foo705.foo

    let tryGetFoo (foo: Foo706) : Foo705 option =
        match foo with
        | Foo706.Foo foo -> Some foo
        | Foo706.Bar -> None
