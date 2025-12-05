namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9381 =
    | Foo of Foo9380
    | Bar

[<RequireQualifiedAccess>]
module Foo9381 =
    let foo: Foo9381 = Foo9381.Foo Foo9380.foo

    let tryGetFoo (foo: Foo9381) : Foo9380 option =
        match foo with
        | Foo9381.Foo foo -> Some foo
        | Foo9381.Bar -> None
