namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9715 =
    | Foo of Foo9714
    | Bar

[<RequireQualifiedAccess>]
module Foo9715 =
    let foo: Foo9715 = Foo9715.Foo Foo9714.foo

    let tryGetFoo (foo: Foo9715) : Foo9714 option =
        match foo with
        | Foo9715.Foo foo -> Some foo
        | Foo9715.Bar -> None
