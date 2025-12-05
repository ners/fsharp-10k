namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9230 =
    | Foo of Foo9229
    | Bar

[<RequireQualifiedAccess>]
module Foo9230 =
    let foo: Foo9230 = Foo9230.Foo Foo9229.foo

    let tryGetFoo (foo: Foo9230) : Foo9229 option =
        match foo with
        | Foo9230.Foo foo -> Some foo
        | Foo9230.Bar -> None
