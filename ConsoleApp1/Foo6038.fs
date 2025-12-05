namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6038 =
    | Foo of Foo6037
    | Bar

[<RequireQualifiedAccess>]
module Foo6038 =
    let foo: Foo6038 = Foo6038.Foo Foo6037.foo

    let tryGetFoo (foo: Foo6038) : Foo6037 option =
        match foo with
        | Foo6038.Foo foo -> Some foo
        | Foo6038.Bar -> None
