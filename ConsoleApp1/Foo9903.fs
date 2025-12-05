namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9903 =
    | Foo of Foo9902
    | Bar

[<RequireQualifiedAccess>]
module Foo9903 =
    let foo: Foo9903 = Foo9903.Foo Foo9902.foo

    let tryGetFoo (foo: Foo9903) : Foo9902 option =
        match foo with
        | Foo9903.Foo foo -> Some foo
        | Foo9903.Bar -> None
