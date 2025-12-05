namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6853 =
    | Foo of Foo6852
    | Bar

[<RequireQualifiedAccess>]
module Foo6853 =
    let foo: Foo6853 = Foo6853.Foo Foo6852.foo

    let tryGetFoo (foo: Foo6853) : Foo6852 option =
        match foo with
        | Foo6853.Foo foo -> Some foo
        | Foo6853.Bar -> None
