namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9346 =
    | Foo of Foo9345
    | Bar

[<RequireQualifiedAccess>]
module Foo9346 =
    let foo: Foo9346 = Foo9346.Foo Foo9345.foo

    let tryGetFoo (foo: Foo9346) : Foo9345 option =
        match foo with
        | Foo9346.Foo foo -> Some foo
        | Foo9346.Bar -> None
