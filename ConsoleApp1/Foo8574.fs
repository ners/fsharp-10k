namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8574 =
    | Foo of Foo8573
    | Bar

[<RequireQualifiedAccess>]
module Foo8574 =
    let foo: Foo8574 = Foo8574.Foo Foo8573.foo

    let tryGetFoo (foo: Foo8574) : Foo8573 option =
        match foo with
        | Foo8574.Foo foo -> Some foo
        | Foo8574.Bar -> None
