namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3008 =
    | Foo of Foo3007
    | Bar

[<RequireQualifiedAccess>]
module Foo3008 =
    let foo: Foo3008 = Foo3008.Foo Foo3007.foo

    let tryGetFoo (foo: Foo3008) : Foo3007 option =
        match foo with
        | Foo3008.Foo foo -> Some foo
        | Foo3008.Bar -> None
