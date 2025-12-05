namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9283 =
    | Foo of Foo9282
    | Bar

[<RequireQualifiedAccess>]
module Foo9283 =
    let foo: Foo9283 = Foo9283.Foo Foo9282.foo

    let tryGetFoo (foo: Foo9283) : Foo9282 option =
        match foo with
        | Foo9283.Foo foo -> Some foo
        | Foo9283.Bar -> None
