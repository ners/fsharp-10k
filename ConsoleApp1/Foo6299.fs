namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6299 =
    | Foo of Foo6298
    | Bar

[<RequireQualifiedAccess>]
module Foo6299 =
    let foo: Foo6299 = Foo6299.Foo Foo6298.foo

    let tryGetFoo (foo: Foo6299) : Foo6298 option =
        match foo with
        | Foo6299.Foo foo -> Some foo
        | Foo6299.Bar -> None
