namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo420 =
    | Foo of Foo419
    | Bar

[<RequireQualifiedAccess>]
module Foo420 =
    let foo: Foo420 = Foo420.Foo Foo419.foo

    let tryGetFoo (foo: Foo420) : Foo419 option =
        match foo with
        | Foo420.Foo foo -> Some foo
        | Foo420.Bar -> None
