namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9177 =
    | Foo of Foo9176
    | Bar

[<RequireQualifiedAccess>]
module Foo9177 =
    let foo: Foo9177 = Foo9177.Foo Foo9176.foo

    let tryGetFoo (foo: Foo9177) : Foo9176 option =
        match foo with
        | Foo9177.Foo foo -> Some foo
        | Foo9177.Bar -> None
