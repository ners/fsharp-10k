namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3038 =
    | Foo of Foo3037
    | Bar

[<RequireQualifiedAccess>]
module Foo3038 =
    let foo: Foo3038 = Foo3038.Foo Foo3037.foo

    let tryGetFoo (foo: Foo3038) : Foo3037 option =
        match foo with
        | Foo3038.Foo foo -> Some foo
        | Foo3038.Bar -> None
