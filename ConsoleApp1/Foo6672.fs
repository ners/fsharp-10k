namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6672 =
    | Foo of Foo6671
    | Bar

[<RequireQualifiedAccess>]
module Foo6672 =
    let foo: Foo6672 = Foo6672.Foo Foo6671.foo

    let tryGetFoo (foo: Foo6672) : Foo6671 option =
        match foo with
        | Foo6672.Foo foo -> Some foo
        | Foo6672.Bar -> None
