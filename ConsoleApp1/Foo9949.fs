namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9949 =
    | Foo of Foo9948
    | Bar

[<RequireQualifiedAccess>]
module Foo9949 =
    let foo: Foo9949 = Foo9949.Foo Foo9948.foo

    let tryGetFoo (foo: Foo9949) : Foo9948 option =
        match foo with
        | Foo9949.Foo foo -> Some foo
        | Foo9949.Bar -> None
