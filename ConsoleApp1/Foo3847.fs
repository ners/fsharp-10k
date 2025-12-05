namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3847 =
    | Foo of Foo3846
    | Bar

[<RequireQualifiedAccess>]
module Foo3847 =
    let foo: Foo3847 = Foo3847.Foo Foo3846.foo

    let tryGetFoo (foo: Foo3847) : Foo3846 option =
        match foo with
        | Foo3847.Foo foo -> Some foo
        | Foo3847.Bar -> None
