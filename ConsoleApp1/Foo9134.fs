namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9134 =
    | Foo of Foo9133
    | Bar

[<RequireQualifiedAccess>]
module Foo9134 =
    let foo: Foo9134 = Foo9134.Foo Foo9133.foo

    let tryGetFoo (foo: Foo9134) : Foo9133 option =
        match foo with
        | Foo9134.Foo foo -> Some foo
        | Foo9134.Bar -> None
