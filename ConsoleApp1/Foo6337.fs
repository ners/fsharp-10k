namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6337 =
    | Foo of Foo6336
    | Bar

[<RequireQualifiedAccess>]
module Foo6337 =
    let foo: Foo6337 = Foo6337.Foo Foo6336.foo

    let tryGetFoo (foo: Foo6337) : Foo6336 option =
        match foo with
        | Foo6337.Foo foo -> Some foo
        | Foo6337.Bar -> None
