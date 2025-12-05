namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9074 =
    | Foo of Foo9073
    | Bar

[<RequireQualifiedAccess>]
module Foo9074 =
    let foo: Foo9074 = Foo9074.Foo Foo9073.foo

    let tryGetFoo (foo: Foo9074) : Foo9073 option =
        match foo with
        | Foo9074.Foo foo -> Some foo
        | Foo9074.Bar -> None
