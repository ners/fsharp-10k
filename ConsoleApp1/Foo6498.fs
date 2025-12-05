namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6498 =
    | Foo of Foo6497
    | Bar

[<RequireQualifiedAccess>]
module Foo6498 =
    let foo: Foo6498 = Foo6498.Foo Foo6497.foo

    let tryGetFoo (foo: Foo6498) : Foo6497 option =
        match foo with
        | Foo6498.Foo foo -> Some foo
        | Foo6498.Bar -> None
