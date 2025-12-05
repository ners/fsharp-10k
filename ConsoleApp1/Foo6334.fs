namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6334 =
    | Foo of Foo6333
    | Bar

[<RequireQualifiedAccess>]
module Foo6334 =
    let foo: Foo6334 = Foo6334.Foo Foo6333.foo

    let tryGetFoo (foo: Foo6334) : Foo6333 option =
        match foo with
        | Foo6334.Foo foo -> Some foo
        | Foo6334.Bar -> None
