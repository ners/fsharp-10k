namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9820 =
    | Foo of Foo9819
    | Bar

[<RequireQualifiedAccess>]
module Foo9820 =
    let foo: Foo9820 = Foo9820.Foo Foo9819.foo

    let tryGetFoo (foo: Foo9820) : Foo9819 option =
        match foo with
        | Foo9820.Foo foo -> Some foo
        | Foo9820.Bar -> None
