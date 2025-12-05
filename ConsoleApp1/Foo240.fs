namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo240 =
    | Foo of Foo239
    | Bar

[<RequireQualifiedAccess>]
module Foo240 =
    let foo: Foo240 = Foo240.Foo Foo239.foo

    let tryGetFoo (foo: Foo240) : Foo239 option =
        match foo with
        | Foo240.Foo foo -> Some foo
        | Foo240.Bar -> None
