namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9902 =
    | Foo of Foo9901
    | Bar

[<RequireQualifiedAccess>]
module Foo9902 =
    let foo: Foo9902 = Foo9902.Foo Foo9901.foo

    let tryGetFoo (foo: Foo9902) : Foo9901 option =
        match foo with
        | Foo9902.Foo foo -> Some foo
        | Foo9902.Bar -> None
