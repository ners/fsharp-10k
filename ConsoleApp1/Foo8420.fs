namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8420 =
    | Foo of Foo8419
    | Bar

[<RequireQualifiedAccess>]
module Foo8420 =
    let foo: Foo8420 = Foo8420.Foo Foo8419.foo

    let tryGetFoo (foo: Foo8420) : Foo8419 option =
        match foo with
        | Foo8420.Foo foo -> Some foo
        | Foo8420.Bar -> None
