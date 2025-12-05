namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6676 =
    | Foo of Foo6675
    | Bar

[<RequireQualifiedAccess>]
module Foo6676 =
    let foo: Foo6676 = Foo6676.Foo Foo6675.foo

    let tryGetFoo (foo: Foo6676) : Foo6675 option =
        match foo with
        | Foo6676.Foo foo -> Some foo
        | Foo6676.Bar -> None
