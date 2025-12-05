namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3946 =
    | Foo of Foo3945
    | Bar

[<RequireQualifiedAccess>]
module Foo3946 =
    let foo: Foo3946 = Foo3946.Foo Foo3945.foo

    let tryGetFoo (foo: Foo3946) : Foo3945 option =
        match foo with
        | Foo3946.Foo foo -> Some foo
        | Foo3946.Bar -> None
