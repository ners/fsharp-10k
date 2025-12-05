namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9161 =
    | Foo of Foo9160
    | Bar

[<RequireQualifiedAccess>]
module Foo9161 =
    let foo: Foo9161 = Foo9161.Foo Foo9160.foo

    let tryGetFoo (foo: Foo9161) : Foo9160 option =
        match foo with
        | Foo9161.Foo foo -> Some foo
        | Foo9161.Bar -> None
