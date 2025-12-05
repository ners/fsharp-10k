namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3010 =
    | Foo of Foo3009
    | Bar

[<RequireQualifiedAccess>]
module Foo3010 =
    let foo: Foo3010 = Foo3010.Foo Foo3009.foo

    let tryGetFoo (foo: Foo3010) : Foo3009 option =
        match foo with
        | Foo3010.Foo foo -> Some foo
        | Foo3010.Bar -> None
