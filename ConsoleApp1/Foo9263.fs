namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9263 =
    | Foo of Foo9262
    | Bar

[<RequireQualifiedAccess>]
module Foo9263 =
    let foo: Foo9263 = Foo9263.Foo Foo9262.foo

    let tryGetFoo (foo: Foo9263) : Foo9262 option =
        match foo with
        | Foo9263.Foo foo -> Some foo
        | Foo9263.Bar -> None
