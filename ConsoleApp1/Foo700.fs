namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo700 =
    | Foo of Foo699
    | Bar

[<RequireQualifiedAccess>]
module Foo700 =
    let foo: Foo700 = Foo700.Foo Foo699.foo

    let tryGetFoo (foo: Foo700) : Foo699 option =
        match foo with
        | Foo700.Foo foo -> Some foo
        | Foo700.Bar -> None
