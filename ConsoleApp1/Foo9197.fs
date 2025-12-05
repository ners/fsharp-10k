namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9197 =
    | Foo of Foo9196
    | Bar

[<RequireQualifiedAccess>]
module Foo9197 =
    let foo: Foo9197 = Foo9197.Foo Foo9196.foo

    let tryGetFoo (foo: Foo9197) : Foo9196 option =
        match foo with
        | Foo9197.Foo foo -> Some foo
        | Foo9197.Bar -> None
