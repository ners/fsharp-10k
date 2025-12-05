namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9253 =
    | Foo of Foo9252
    | Bar

[<RequireQualifiedAccess>]
module Foo9253 =
    let foo: Foo9253 = Foo9253.Foo Foo9252.foo

    let tryGetFoo (foo: Foo9253) : Foo9252 option =
        match foo with
        | Foo9253.Foo foo -> Some foo
        | Foo9253.Bar -> None
