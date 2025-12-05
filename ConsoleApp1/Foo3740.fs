namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3740 =
    | Foo of Foo3739
    | Bar

[<RequireQualifiedAccess>]
module Foo3740 =
    let foo: Foo3740 = Foo3740.Foo Foo3739.foo

    let tryGetFoo (foo: Foo3740) : Foo3739 option =
        match foo with
        | Foo3740.Foo foo -> Some foo
        | Foo3740.Bar -> None
