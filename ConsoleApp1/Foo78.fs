namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo78 =
    | Foo of Foo77
    | Bar

[<RequireQualifiedAccess>]
module Foo78 =
    let foo: Foo78 = Foo78.Foo Foo77.foo

    let tryGetFoo (foo: Foo78) : Foo77 option =
        match foo with
        | Foo78.Foo foo -> Some foo
        | Foo78.Bar -> None
