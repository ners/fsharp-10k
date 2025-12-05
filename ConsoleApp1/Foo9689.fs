namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9689 =
    | Foo of Foo9688
    | Bar

[<RequireQualifiedAccess>]
module Foo9689 =
    let foo: Foo9689 = Foo9689.Foo Foo9688.foo

    let tryGetFoo (foo: Foo9689) : Foo9688 option =
        match foo with
        | Foo9689.Foo foo -> Some foo
        | Foo9689.Bar -> None
