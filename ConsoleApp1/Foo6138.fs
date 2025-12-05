namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6138 =
    | Foo of Foo6137
    | Bar

[<RequireQualifiedAccess>]
module Foo6138 =
    let foo: Foo6138 = Foo6138.Foo Foo6137.foo

    let tryGetFoo (foo: Foo6138) : Foo6137 option =
        match foo with
        | Foo6138.Foo foo -> Some foo
        | Foo6138.Bar -> None
