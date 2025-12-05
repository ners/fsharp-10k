namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9738 =
    | Foo of Foo9737
    | Bar

[<RequireQualifiedAccess>]
module Foo9738 =
    let foo: Foo9738 = Foo9738.Foo Foo9737.foo

    let tryGetFoo (foo: Foo9738) : Foo9737 option =
        match foo with
        | Foo9738.Foo foo -> Some foo
        | Foo9738.Bar -> None
