namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2038 =
    | Foo of Foo2037
    | Bar

[<RequireQualifiedAccess>]
module Foo2038 =
    let foo: Foo2038 = Foo2038.Foo Foo2037.foo

    let tryGetFoo (foo: Foo2038) : Foo2037 option =
        match foo with
        | Foo2038.Foo foo -> Some foo
        | Foo2038.Bar -> None
