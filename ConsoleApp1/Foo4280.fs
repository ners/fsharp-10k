namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4280 =
    | Foo of Foo4279
    | Bar

[<RequireQualifiedAccess>]
module Foo4280 =
    let foo: Foo4280 = Foo4280.Foo Foo4279.foo

    let tryGetFoo (foo: Foo4280) : Foo4279 option =
        match foo with
        | Foo4280.Foo foo -> Some foo
        | Foo4280.Bar -> None
