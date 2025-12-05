namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo864 =
    | Foo of Foo863
    | Bar

[<RequireQualifiedAccess>]
module Foo864 =
    let foo: Foo864 = Foo864.Foo Foo863.foo

    let tryGetFoo (foo: Foo864) : Foo863 option =
        match foo with
        | Foo864.Foo foo -> Some foo
        | Foo864.Bar -> None
