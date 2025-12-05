namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9954 =
    | Foo of Foo9953
    | Bar

[<RequireQualifiedAccess>]
module Foo9954 =
    let foo: Foo9954 = Foo9954.Foo Foo9953.foo

    let tryGetFoo (foo: Foo9954) : Foo9953 option =
        match foo with
        | Foo9954.Foo foo -> Some foo
        | Foo9954.Bar -> None
