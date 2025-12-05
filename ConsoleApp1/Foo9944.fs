namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9944 =
    | Foo of Foo9943
    | Bar

[<RequireQualifiedAccess>]
module Foo9944 =
    let foo: Foo9944 = Foo9944.Foo Foo9943.foo

    let tryGetFoo (foo: Foo9944) : Foo9943 option =
        match foo with
        | Foo9944.Foo foo -> Some foo
        | Foo9944.Bar -> None
