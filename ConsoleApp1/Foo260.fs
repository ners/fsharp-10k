namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo260 =
    | Foo of Foo259
    | Bar

[<RequireQualifiedAccess>]
module Foo260 =
    let foo: Foo260 = Foo260.Foo Foo259.foo

    let tryGetFoo (foo: Foo260) : Foo259 option =
        match foo with
        | Foo260.Foo foo -> Some foo
        | Foo260.Bar -> None
