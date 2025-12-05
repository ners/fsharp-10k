namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo10000 =
    | Foo of Foo9999
    | Bar

[<RequireQualifiedAccess>]
module Foo10000 =
    let foo: Foo10000 = Foo10000.Foo Foo9999.foo

    let tryGetFoo (foo: Foo10000) : Foo9999 option =
        match foo with
        | Foo10000.Foo foo -> Some foo
        | Foo10000.Bar -> None
