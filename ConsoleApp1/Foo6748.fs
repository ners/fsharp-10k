namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6748 =
    | Foo of Foo6747
    | Bar

[<RequireQualifiedAccess>]
module Foo6748 =
    let foo: Foo6748 = Foo6748.Foo Foo6747.foo

    let tryGetFoo (foo: Foo6748) : Foo6747 option =
        match foo with
        | Foo6748.Foo foo -> Some foo
        | Foo6748.Bar -> None
