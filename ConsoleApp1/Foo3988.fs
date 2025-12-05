namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3988 =
    | Foo of Foo3987
    | Bar

[<RequireQualifiedAccess>]
module Foo3988 =
    let foo: Foo3988 = Foo3988.Foo Foo3987.foo

    let tryGetFoo (foo: Foo3988) : Foo3987 option =
        match foo with
        | Foo3988.Foo foo -> Some foo
        | Foo3988.Bar -> None
