namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8038 =
    | Foo of Foo8037
    | Bar

[<RequireQualifiedAccess>]
module Foo8038 =
    let foo: Foo8038 = Foo8038.Foo Foo8037.foo

    let tryGetFoo (foo: Foo8038) : Foo8037 option =
        match foo with
        | Foo8038.Foo foo -> Some foo
        | Foo8038.Bar -> None
