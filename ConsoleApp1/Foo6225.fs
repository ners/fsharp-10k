namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6225 =
    | Foo of Foo6224
    | Bar

[<RequireQualifiedAccess>]
module Foo6225 =
    let foo: Foo6225 = Foo6225.Foo Foo6224.foo

    let tryGetFoo (foo: Foo6225) : Foo6224 option =
        match foo with
        | Foo6225.Foo foo -> Some foo
        | Foo6225.Bar -> None
