namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3240 =
    | Foo of Foo3239
    | Bar

[<RequireQualifiedAccess>]
module Foo3240 =
    let foo: Foo3240 = Foo3240.Foo Foo3239.foo

    let tryGetFoo (foo: Foo3240) : Foo3239 option =
        match foo with
        | Foo3240.Foo foo -> Some foo
        | Foo3240.Bar -> None
