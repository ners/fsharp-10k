namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9688 =
    | Foo of Foo9687
    | Bar

[<RequireQualifiedAccess>]
module Foo9688 =
    let foo: Foo9688 = Foo9688.Foo Foo9687.foo

    let tryGetFoo (foo: Foo9688) : Foo9687 option =
        match foo with
        | Foo9688.Foo foo -> Some foo
        | Foo9688.Bar -> None
