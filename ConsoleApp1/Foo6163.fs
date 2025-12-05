namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6163 =
    | Foo of Foo6162
    | Bar

[<RequireQualifiedAccess>]
module Foo6163 =
    let foo: Foo6163 = Foo6163.Foo Foo6162.foo

    let tryGetFoo (foo: Foo6163) : Foo6162 option =
        match foo with
        | Foo6163.Foo foo -> Some foo
        | Foo6163.Bar -> None
