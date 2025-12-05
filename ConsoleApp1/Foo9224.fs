namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9224 =
    | Foo of Foo9223
    | Bar

[<RequireQualifiedAccess>]
module Foo9224 =
    let foo: Foo9224 = Foo9224.Foo Foo9223.foo

    let tryGetFoo (foo: Foo9224) : Foo9223 option =
        match foo with
        | Foo9224.Foo foo -> Some foo
        | Foo9224.Bar -> None
