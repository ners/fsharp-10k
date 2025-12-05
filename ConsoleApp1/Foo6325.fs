namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6325 =
    | Foo of Foo6324
    | Bar

[<RequireQualifiedAccess>]
module Foo6325 =
    let foo: Foo6325 = Foo6325.Foo Foo6324.foo

    let tryGetFoo (foo: Foo6325) : Foo6324 option =
        match foo with
        | Foo6325.Foo foo -> Some foo
        | Foo6325.Bar -> None
