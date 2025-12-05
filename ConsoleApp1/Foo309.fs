namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo309 =
    | Foo of Foo308
    | Bar

[<RequireQualifiedAccess>]
module Foo309 =
    let foo: Foo309 = Foo309.Foo Foo308.foo

    let tryGetFoo (foo: Foo309) : Foo308 option =
        match foo with
        | Foo309.Foo foo -> Some foo
        | Foo309.Bar -> None
