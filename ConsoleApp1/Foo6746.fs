namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6746 =
    | Foo of Foo6745
    | Bar

[<RequireQualifiedAccess>]
module Foo6746 =
    let foo: Foo6746 = Foo6746.Foo Foo6745.foo

    let tryGetFoo (foo: Foo6746) : Foo6745 option =
        match foo with
        | Foo6746.Foo foo -> Some foo
        | Foo6746.Bar -> None
