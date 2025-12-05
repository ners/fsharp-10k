namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9276 =
    | Foo of Foo9275
    | Bar

[<RequireQualifiedAccess>]
module Foo9276 =
    let foo: Foo9276 = Foo9276.Foo Foo9275.foo

    let tryGetFoo (foo: Foo9276) : Foo9275 option =
        match foo with
        | Foo9276.Foo foo -> Some foo
        | Foo9276.Bar -> None
