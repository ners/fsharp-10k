namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6326 =
    | Foo of Foo6325
    | Bar

[<RequireQualifiedAccess>]
module Foo6326 =
    let foo: Foo6326 = Foo6326.Foo Foo6325.foo

    let tryGetFoo (foo: Foo6326) : Foo6325 option =
        match foo with
        | Foo6326.Foo foo -> Some foo
        | Foo6326.Bar -> None
