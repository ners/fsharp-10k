namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3886 =
    | Foo of Foo3885
    | Bar

[<RequireQualifiedAccess>]
module Foo3886 =
    let foo: Foo3886 = Foo3886.Foo Foo3885.foo

    let tryGetFoo (foo: Foo3886) : Foo3885 option =
        match foo with
        | Foo3886.Foo foo -> Some foo
        | Foo3886.Bar -> None
