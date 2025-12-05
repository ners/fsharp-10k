namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3739 =
    | Foo of Foo3738
    | Bar

[<RequireQualifiedAccess>]
module Foo3739 =
    let foo: Foo3739 = Foo3739.Foo Foo3738.foo

    let tryGetFoo (foo: Foo3739) : Foo3738 option =
        match foo with
        | Foo3739.Foo foo -> Some foo
        | Foo3739.Bar -> None
