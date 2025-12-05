namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6466 =
    | Foo of Foo6465
    | Bar

[<RequireQualifiedAccess>]
module Foo6466 =
    let foo: Foo6466 = Foo6466.Foo Foo6465.foo

    let tryGetFoo (foo: Foo6466) : Foo6465 option =
        match foo with
        | Foo6466.Foo foo -> Some foo
        | Foo6466.Bar -> None
