namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9141 =
    | Foo of Foo9140
    | Bar

[<RequireQualifiedAccess>]
module Foo9141 =
    let foo: Foo9141 = Foo9141.Foo Foo9140.foo

    let tryGetFoo (foo: Foo9141) : Foo9140 option =
        match foo with
        | Foo9141.Foo foo -> Some foo
        | Foo9141.Bar -> None
