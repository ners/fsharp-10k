namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6620 =
    | Foo of Foo6619
    | Bar

[<RequireQualifiedAccess>]
module Foo6620 =
    let foo: Foo6620 = Foo6620.Foo Foo6619.foo

    let tryGetFoo (foo: Foo6620) : Foo6619 option =
        match foo with
        | Foo6620.Foo foo -> Some foo
        | Foo6620.Bar -> None
