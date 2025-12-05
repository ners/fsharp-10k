namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9000 =
    | Foo of Foo8999
    | Bar

[<RequireQualifiedAccess>]
module Foo9000 =
    let foo: Foo9000 = Foo9000.Foo Foo8999.foo

    let tryGetFoo (foo: Foo9000) : Foo8999 option =
        match foo with
        | Foo9000.Foo foo -> Some foo
        | Foo9000.Bar -> None
