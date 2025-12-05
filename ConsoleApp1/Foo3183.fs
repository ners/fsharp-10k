namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3183 =
    | Foo of Foo3182
    | Bar

[<RequireQualifiedAccess>]
module Foo3183 =
    let foo: Foo3183 = Foo3183.Foo Foo3182.foo

    let tryGetFoo (foo: Foo3183) : Foo3182 option =
        match foo with
        | Foo3183.Foo foo -> Some foo
        | Foo3183.Bar -> None
