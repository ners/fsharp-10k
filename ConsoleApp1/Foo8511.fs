namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8511 =
    | Foo of Foo8510
    | Bar

[<RequireQualifiedAccess>]
module Foo8511 =
    let foo: Foo8511 = Foo8511.Foo Foo8510.foo

    let tryGetFoo (foo: Foo8511) : Foo8510 option =
        match foo with
        | Foo8511.Foo foo -> Some foo
        | Foo8511.Bar -> None
