namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9665 =
    | Foo of Foo9664
    | Bar

[<RequireQualifiedAccess>]
module Foo9665 =
    let foo: Foo9665 = Foo9665.Foo Foo9664.foo

    let tryGetFoo (foo: Foo9665) : Foo9664 option =
        match foo with
        | Foo9665.Foo foo -> Some foo
        | Foo9665.Bar -> None
