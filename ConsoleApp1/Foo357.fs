namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo357 =
    | Foo of Foo356
    | Bar

[<RequireQualifiedAccess>]
module Foo357 =
    let foo: Foo357 = Foo357.Foo Foo356.foo

    let tryGetFoo (foo: Foo357) : Foo356 option =
        match foo with
        | Foo357.Foo foo -> Some foo
        | Foo357.Bar -> None
