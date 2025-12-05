namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3009 =
    | Foo of Foo3008
    | Bar

[<RequireQualifiedAccess>]
module Foo3009 =
    let foo: Foo3009 = Foo3009.Foo Foo3008.foo

    let tryGetFoo (foo: Foo3009) : Foo3008 option =
        match foo with
        | Foo3009.Foo foo -> Some foo
        | Foo3009.Bar -> None
