namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9761 =
    | Foo of Foo9760
    | Bar

[<RequireQualifiedAccess>]
module Foo9761 =
    let foo: Foo9761 = Foo9761.Foo Foo9760.foo

    let tryGetFoo (foo: Foo9761) : Foo9760 option =
        match foo with
        | Foo9761.Foo foo -> Some foo
        | Foo9761.Bar -> None
