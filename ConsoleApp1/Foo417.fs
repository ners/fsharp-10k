namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo417 =
    | Foo of Foo416
    | Bar

[<RequireQualifiedAccess>]
module Foo417 =
    let foo: Foo417 = Foo417.Foo Foo416.foo

    let tryGetFoo (foo: Foo417) : Foo416 option =
        match foo with
        | Foo417.Foo foo -> Some foo
        | Foo417.Bar -> None
