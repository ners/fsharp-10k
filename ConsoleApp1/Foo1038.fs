namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1038 =
    | Foo of Foo1037
    | Bar

[<RequireQualifiedAccess>]
module Foo1038 =
    let foo: Foo1038 = Foo1038.Foo Foo1037.foo

    let tryGetFoo (foo: Foo1038) : Foo1037 option =
        match foo with
        | Foo1038.Foo foo -> Some foo
        | Foo1038.Bar -> None
