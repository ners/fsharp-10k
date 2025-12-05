namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3035 =
    | Foo of Foo3034
    | Bar

[<RequireQualifiedAccess>]
module Foo3035 =
    let foo: Foo3035 = Foo3035.Foo Foo3034.foo

    let tryGetFoo (foo: Foo3035) : Foo3034 option =
        match foo with
        | Foo3035.Foo foo -> Some foo
        | Foo3035.Bar -> None
