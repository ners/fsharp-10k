namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9290 =
    | Foo of Foo9289
    | Bar

[<RequireQualifiedAccess>]
module Foo9290 =
    let foo: Foo9290 = Foo9290.Foo Foo9289.foo

    let tryGetFoo (foo: Foo9290) : Foo9289 option =
        match foo with
        | Foo9290.Foo foo -> Some foo
        | Foo9290.Bar -> None
