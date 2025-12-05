namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3347 =
    | Foo of Foo3346
    | Bar

[<RequireQualifiedAccess>]
module Foo3347 =
    let foo: Foo3347 = Foo3347.Foo Foo3346.foo

    let tryGetFoo (foo: Foo3347) : Foo3346 option =
        match foo with
        | Foo3347.Foo foo -> Some foo
        | Foo3347.Bar -> None
