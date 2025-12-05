namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9873 =
    | Foo of Foo9872
    | Bar

[<RequireQualifiedAccess>]
module Foo9873 =
    let foo: Foo9873 = Foo9873.Foo Foo9872.foo

    let tryGetFoo (foo: Foo9873) : Foo9872 option =
        match foo with
        | Foo9873.Foo foo -> Some foo
        | Foo9873.Bar -> None
